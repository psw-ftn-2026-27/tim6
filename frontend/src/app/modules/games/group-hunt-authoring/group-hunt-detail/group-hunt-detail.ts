import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, input, signal } from '@angular/core';
import { form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { MapCoordinate } from '../../../../shared/geographic-map/geographic-map';
import { fileKey } from '../../../../shared/image-uploading/image-upload/image-upload';
import { ImageUploading } from '../../../../shared/image-uploading/image-uploading';
import { serverMessage } from '../../../../shared/util/server-message';
import { GroupHuntDto, StationDto, StationMoveDirection } from '../../api/games-api-types';
import {
  EMPTY_GROUP_HUNT_DETAILS,
  GroupHuntDetailsFields,
  GroupHuntDetailsInput,
  groupHuntDetailsSchema,
  toGroupHuntDetailsDto,
} from '../group-hunt-details-fields/group-hunt-details-fields';
import { GroupHuntOverview } from '../group-hunt-overview/group-hunt-overview';
import { StationCard } from '../station-card/station-card';
import {
  PhotoSlot,
  StationInput,
  cluesIncomplete,
  emptySlot,
  stationSchema,
  toStationContentDto,
  toStationInput,
  uploadPending,
} from '../station-fields/station-fields';
import { StationForm } from '../station-form/station-form';
import { GroupHuntAuthoring } from '../group-hunt-authoring';

// The section open on the page: the basic data or one station. At most one is open at a time.
type OpenSection = 'details' | 'station' | null;

// One hunt with its stations. While the hunt is a draft, its basic data and stations are changed
// here, one section at a time, and it can be published; otherwise the page is read-only.
@Component({
  host: { '(window:pagehide)': 'onPageHide()' },
  imports: [GroupHuntDetailsFields, GroupHuntOverview, RouterLink, StationCard, StationForm],
  selector: 'app-group-hunt-detail',
  styleUrl: './group-hunt-detail.scss',
  templateUrl: './group-hunt-detail.html',
})
export class GroupHuntDetail {
  private readonly groupHuntAuthoring = inject(GroupHuntAuthoring);
  private readonly imageUploading = inject(ImageUploading);

  readonly id = input.required<string>();

  protected readonly hunt = httpResource<GroupHuntDto>(() => `/api/games/group-hunts/${this.id()}`);
  protected readonly loadError = computed(() =>
    serverMessage(this.hunt.error(), 'The group hunt could not be loaded.'),
  );
  protected readonly editable = computed(
    () => this.hunt.hasValue() && this.hunt.value().status === 'Draft',
  );

  protected readonly section = signal<OpenSection>(null);
  // The station being edited; null while a new station is entered.
  protected readonly editingStationId = signal<string | null>(null);
  protected readonly pending = signal(false);
  // The server's refusal of saving the open section, shown above its form.
  protected readonly formError = signal<string | null>(null);
  protected readonly confirmingPublish = signal(false);
  protected readonly publishError = signal<string | null>(null);
  // The refusal of a station action is shown on the card where it was clicked.
  protected readonly stationErrorId = signal<string | null>(null);
  protected readonly stationError = signal<string | null>(null);

  // Keys are never reused, so an upload that finishes after its slot is gone finds nothing.
  // Declared before the station form, which takes its first key.
  private nextKey = 0;
  // References uploaded from the station section and not saved yet.
  private uploaded: string[] = [];

  protected readonly detailsForm = form(
    signal<GroupHuntDetailsInput>({ ...EMPTY_GROUP_HUNT_DETAILS }),
    groupHuntDetailsSchema,
  );
  protected readonly stationForm = form(signal<StationInput>(this.emptyStation()), stationSchema);
  protected readonly stationSaveDisabled = computed(() => {
    const value = this.stationForm().value();
    return (
      !this.stationForm().valid() ||
      cluesIncomplete(value) ||
      uploadPending(value) ||
      this.pending()
    );
  });
  // Card actions wait while a command runs or a section or confirmation is open.
  protected readonly busy = computed(
    () => this.pending() || this.section() !== null || this.confirmingPublish(),
  );

  constructor() {
    // Photos uploaded but never saved are deleted when the page is left.
    inject(DestroyRef).onDestroy(() => this.imageUploading.deleteAll(this.uploaded, false));
  }

  protected onPageHide(): void {
    this.imageUploading.deleteAll(this.uploaded, true);
  }

  protected openDetails(hunt: GroupHuntDto): void {
    this.closeSection();
    this.detailsForm().reset({
      name: hunt.name,
      description: hunt.description,
      meetingPoint: hunt.meetingPoint,
      meetingPointDescription: hunt.meetingPointDescription,
      minGroupSize: hunt.minGroupSize,
      maxGroupSize: hunt.maxGroupSize,
      xp: hunt.xp,
    });
    this.section.set('details');
  }

  protected selectMeetingPoint(coordinate: MapCoordinate): void {
    this.detailsForm
      .meetingPoint()
      .value.set({ latitude: coordinate.latitude, longitude: coordinate.longitude });
  }

  protected async saveDetails(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.detailsForm().valid()) {
      return;
    }
    await this.runSave('The details were not saved.', () =>
      this.groupHuntAuthoring.editDetails(
        this.id(),
        toGroupHuntDetailsDto(this.detailsForm().value()),
      ),
    );
  }

  // A new station when station is null; otherwise the form is filled with the saved station.
  protected openStation(station: StationDto | null): void {
    this.closeSection();
    this.editingStationId.set(station?.id ?? null);
    this.stationForm().reset(
      station === null ? this.emptyStation() : toStationInput(station, () => this.nextKey++),
    );
    this.section.set('station');
  }

  protected cancelSection(): void {
    this.closeSection();
  }

  protected selectStationLocation(coordinate: MapCoordinate): void {
    this.stationForm
      .location()
      .value.set({ latitude: coordinate.latitude, longitude: coordinate.longitude });
  }

  protected addClue(): void {
    this.stationForm
      .clues()
      .value.update((clues) => [
        ...clues,
        { ...emptySlot(this.nextKey++), kind: 'text', text: '' },
      ]);
  }

  // The clue's photo uploaded in this section is deleted at once; a saved photo stays.
  protected removeClue(key: number): void {
    const clue = this.stationForm
      .clues()
      .value()
      .find((candidate) => candidate.key === key);
    const references = (clue?.images ?? [])
      .map((image) => image.reference)
      .filter((reference) => this.uploaded.includes(reference));
    this.imageUploading.deleteAll(references, false);
    this.uploaded = this.uploaded.filter((reference) => !references.includes(reference));
    this.stationForm.clues().value.update((clues) => clues.filter((c) => c.key !== key));
  }

  protected async uploadFiles(key: number, files: File[]): Promise<void> {
    this.updateSlot(key, (slot) => ({ ...slot, imageErrors: [] }));
    for (const file of files) {
      this.updateSlot(key, (slot) => ({ ...slot, pendingFiles: [...slot.pendingFiles, file] }));
      try {
        const reference = await this.imageUploading.upload(file);
        // The section was closed or the clue removed while the photo uploaded, so nothing will save it.
        if (!this.slotExists(key)) {
          this.imageUploading.deleteAll([reference], false);
          continue;
        }
        this.uploaded.push(reference);
        const image = { reference, fileKey: fileKey(file) };
        this.updateSlot(key, (slot) => ({ ...slot, images: [...slot.images, image] }));
      } catch (failure) {
        const reason = serverMessage(failure, 'Could not upload the photo.');
        const error = { fileName: file.name, reason };
        this.updateSlot(key, (slot) => ({ ...slot, imageErrors: [...slot.imageErrors, error] }));
      } finally {
        this.updateSlot(key, (slot) => ({
          ...slot,
          pendingFiles: slot.pendingFiles.filter((pendingFile) => pendingFile !== file),
        }));
      }
    }
  }

  // A saved photo is only removed from the form; saving the station replaces it.
  protected async removeImage(key: number, reference: string): Promise<void> {
    this.updateSlot(key, (slot) => ({ ...slot, imageErrors: [] }));
    if (this.uploaded.includes(reference)) {
      try {
        await this.imageUploading.delete(reference);
        this.uploaded = this.uploaded.filter((uploaded) => uploaded !== reference);
      } catch (failure) {
        const reason = serverMessage(failure, 'Could not delete the photo.');
        this.updateSlot(key, (slot) => ({ ...slot, imageErrors: [{ fileName: 'Photo', reason }] }));
        return;
      }
    }
    this.updateSlot(key, (slot) => ({
      ...slot,
      images: slot.images.filter((image) => image.reference !== reference),
    }));
  }

  protected async saveStation(event: Event): Promise<void> {
    event.preventDefault();
    if (this.stationSaveDisabled()) {
      return;
    }
    const dto = toStationContentDto(this.stationForm().value());
    const stationId = this.editingStationId();
    // A photo of a clue switched to text is not saved, so it is deleted.
    const saved = [dto.photo, ...dto.clues.map((clue) => clue.photo)];
    const unsaved = this.uploaded.filter((reference) => !saved.includes(reference));
    await this.runSave('The station was not saved.', async () => {
      if (stationId === null) {
        await this.groupHuntAuthoring.addStation(this.id(), dto);
      } else {
        await this.groupHuntAuthoring.editStation(this.id(), stationId, dto);
      }
      this.imageUploading.deleteAll(unsaved, false);
      // The uploaded photos are saved now, so closing the section must not delete them.
      this.uploaded = [];
    });
  }

  protected async removeStation(stationId: string): Promise<void> {
    await this.runStationAction(stationId, () =>
      this.groupHuntAuthoring.removeStation(this.id(), stationId),
    );
  }

  protected async moveStation(stationId: string, direction: StationMoveDirection): Promise<void> {
    await this.runStationAction(stationId, () =>
      this.groupHuntAuthoring.moveStation(this.id(), stationId, direction),
    );
  }

  protected startPublish(): void {
    this.publishError.set(null);
    this.confirmingPublish.set(true);
  }

  protected cancelPublish(): void {
    this.confirmingPublish.set(false);
  }

  // A refusal says what is missing; the hunt stays a draft.
  protected async publish(): Promise<void> {
    this.pending.set(true);
    this.publishError.set(null);
    try {
      await this.groupHuntAuthoring.publish(this.id());
      this.hunt.reload();
    } catch (failure) {
      this.publishError.set(serverMessage(failure, 'The group hunt was not published.'));
      // Read again after a refusal too, so the page shows the hunt's current state.
      this.hunt.reload();
    } finally {
      this.confirmingPublish.set(false);
      this.pending.set(false);
    }
  }

  // Saves the open section; on success it closes and the hunt is read again, on a refusal the
  // administrator stays in the form with what they entered.
  private async runSave(fallback: string, save: () => Promise<void>): Promise<void> {
    this.pending.set(true);
    this.formError.set(null);
    try {
      await save();
      this.closeSection();
      this.hunt.reload();
    } catch (failure) {
      this.formError.set(serverMessage(failure, fallback));
    } finally {
      this.pending.set(false);
    }
  }

  private async runStationAction(stationId: string, action: () => Promise<void>): Promise<void> {
    this.pending.set(true);
    this.stationErrorId.set(null);
    this.stationError.set(null);
    this.publishError.set(null);
    try {
      await action();
      this.hunt.reload();
    } catch (failure) {
      this.stationErrorId.set(stationId);
      this.stationError.set(serverMessage(failure, 'The station was not changed.'));
      // Read again after a refusal too, so the page shows the hunt's current state.
      this.hunt.reload();
    } finally {
      this.pending.set(false);
    }
  }

  // Closes the open section and deletes the photos it uploaded and did not save.
  private closeSection(): void {
    this.imageUploading.deleteAll(this.uploaded, false);
    this.uploaded = [];
    this.section.set(null);
    this.editingStationId.set(null);
    this.formError.set(null);
    this.stationErrorId.set(null);
    this.publishError.set(null);
    this.stationForm().reset(this.emptyStation());
  }

  private emptyStation(): StationInput {
    return {
      location: null,
      radiusInMeters: null,
      photo: emptySlot(this.nextKey++),
      clues: [],
      helpClue: '',
    };
  }

  private slotExists(key: number): boolean {
    const value = this.stationForm().value();
    return value.photo.key === key || value.clues.some((clue) => clue.key === key);
  }

  // Changes the station's photo slot or the clue with that key.
  private updateSlot(key: number, change: (slot: PhotoSlot) => PhotoSlot): void {
    this.stationForm().value.update((value) => ({
      ...value,
      photo: value.photo.key === key ? change(value.photo) : value.photo,
      clues: value.clues.map((clue) => (clue.key === key ? { ...clue, ...change(clue) } : clue)),
    }));
  }
}
