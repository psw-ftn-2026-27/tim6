import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, max, maxLength, min, required } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import {
  GeographicMap,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { ChallengeStatus, LocationDto, SocialChallengeDto } from '../../api/games-api-types';
import { ChallengeAction, ChallengeCard, shortTime } from '../challenge-card/challenge-card';
import { SocialChallengeAuthoring } from '../social-challenge-authoring';

type ChallengeSort = 'newest' | 'oldest' | 'name' | 'xp';

@Component({
  imports: [ChallengeCard, FormField, GeographicMap, RouterLink],
  selector: 'app-challenge-list',
  styleUrl: './challenge-list.scss',
  templateUrl: './challenge-list.html',
})
export class ChallengeList {
  private readonly socialChallengeAuthoring = inject(SocialChallengeAuthoring);
  private readonly auth = inject(Auth);

  protected readonly isAdministrator = computed(
    () => this.auth.user()?.roles.includes('administrator') ?? false,
  );

  protected readonly challenges = httpResource<SocialChallengeDto[]>(
    () => '/api/games/social-challenges',
  );

  // The "i" section that explains social challenges; closed until the "i" button is clicked.
  protected readonly infoOpen = signal(false);

  // The server returns the whole list, so search, status filter and sort run here and combine.
  private readonly filterModel = signal<{
    name: string;
    status: ChallengeStatus | '';
    sort: ChallengeSort;
  }>({ name: '', status: '', sort: 'newest' });

  protected readonly filterForm = form(this.filterModel);

  protected readonly visibleChallenges = computed<SocialChallengeDto[]>(() => {
    const all = this.challenges.value() ?? [];
    const name = this.filterModel().name.trim().toLowerCase();
    const status = this.filterModel().status;
    const sort = this.filterModel().sort;
    const matching = all.filter(
      (challenge) =>
        challenge.name.toLowerCase().includes(name) &&
        (status === '' || challenge.status === status),
    );
    return matching.sort((a, b) => {
      switch (sort) {
        case 'newest':
          return new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime();
        case 'oldest':
          return new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime();
        case 'name':
          return a.name.localeCompare(b.name);
        case 'xp':
          return b.xp - a.xp;
      }
    });
  });

  protected readonly editingChallengeId = signal<string | null>(null);
  protected readonly confirmingChallengeId = signal<string | null>(null);
  protected readonly confirmingAction = signal<ChallengeAction | null>(null);
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly editError = signal<string | null>(null);

  // A map click is not typed text, so the chosen location is kept next to the form.
  protected readonly editLocation = signal<LocationDto | null>(null);
  // The map shows the saved location as a pin; a click places the chosen one beside it.
  protected readonly editSavedPins = signal<MapPin[]>([]);

  // The time-window rules (start and end differ, 1 to 6 hours, may cross midnight) are
  // checked by the server; its message is shown in the edit form.
  protected readonly editForm = form(
    signal({
      name: '',
      start: '',
      end: '',
      requiredPeople: 2,
      rangeInMeters: 20,
      xp: 1,
      exitMessage: '',
    }),
    (path) => {
      required(path.name, { message: 'Name is required.' });
      maxLength(path.name, 200, { message: 'Name can have at most 200 characters.' });
      required(path.start, { message: 'Start is required.' });
      required(path.end, { message: 'End is required.' });
      required(path.requiredPeople, { message: 'Number of people is required.' });
      min(path.requiredPeople, 2, { message: 'At least 2 people are required.' });
      max(path.requiredPeople, 30, { message: 'At most 30 people are allowed.' });
      required(path.rangeInMeters, { message: 'Range is required.' });
      min(path.rangeInMeters, 20, { message: 'Range is at least 20 m.' });
      max(path.rangeInMeters, 300, { message: 'Range is at most 300 m.' });
      required(path.xp, { message: 'XP is required.' });
      min(path.xp, 1, { message: 'XP must be between 1 and 100.' });
      max(path.xp, 100, { message: 'XP must be between 1 and 100.' });
      required(path.exitMessage, { message: 'Exit message is required.' });
    },
  );

  protected toggleInfo(): void {
    this.infoOpen.update((open) => !open);
  }

  protected closeInfo(): void {
    this.infoOpen.set(false);
  }

  protected startEdit(challenge: SocialChallengeDto): void {
    this.cancelAction();
    this.editError.set(null);
    this.editingChallengeId.set(challenge.id);
    this.editLocation.set(challenge.location);
    this.editSavedPins.set(challenge.location === null ? [] : [challenge.location]);
    this.editForm().reset({
      name: challenge.name,
      // The form takes "HH:mm" and sends it back that way.
      start: shortTime(challenge.timeWindow.start),
      end: shortTime(challenge.timeWindow.end),
      requiredPeople: challenge.requiredPeople,
      rangeInMeters: challenge.rangeInMeters,
      xp: challenge.xp,
      exitMessage: challenge.exitMessage,
    });
  }

  protected cancelEdit(): void {
    this.editingChallengeId.set(null);
    this.editError.set(null);
  }

  protected async save(event: Event, challenge: SocialChallengeDto): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.editError.set(null);
    try {
      await this.socialChallengeAuthoring.update(challenge.id, {
        name: this.editForm.name().value(),
        timeWindow: { start: this.editForm.start().value(), end: this.editForm.end().value() },
        requiredPeople: this.editForm.requiredPeople().value(),
        rangeInMeters: this.editForm.rangeInMeters().value(),
        xp: this.editForm.xp().value(),
        exitMessage: this.editForm.exitMessage().value(),
        location: this.editLocation(),
      });
      this.editingChallengeId.set(null);
      this.challenges.reload();
    } catch (failure) {
      this.editError.set(serverMessage(failure, 'The changes were not saved.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected onLocationSelected(coordinate: MapCoordinate): void {
    this.editLocation.set({ latitude: coordinate.latitude, longitude: coordinate.longitude });
  }

  // The draft is saved with an empty location, which the server removes.
  protected removeLocation(): void {
    this.editLocation.set(null);
    this.editSavedPins.set([]);
  }

  protected startAction(challengeId: string, action: ChallengeAction): void {
    this.cancelEdit();
    this.confirmingChallengeId.set(challengeId);
    this.confirmingAction.set(action);
  }

  protected cancelAction(): void {
    this.confirmingChallengeId.set(null);
    this.confirmingAction.set(null);
  }

  protected async runAction(challenge: SocialChallengeDto, action: ChallengeAction): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      switch (action) {
        case 'publish':
        case 'republish':
          await this.socialChallengeAuthoring.publish(challenge.id);
          break;
        case 'retire':
          await this.socialChallengeAuthoring.retire(challenge.id);
          break;
        case 'archive':
          await this.socialChallengeAuthoring.archive(challenge.id);
          break;
        case 'delete':
          await this.socialChallengeAuthoring.delete(challenge.id);
          break;
      }
      this.cancelAction();
      this.challenges.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The action was not completed.'));
    } finally {
      this.pending.set(false);
    }
  }
}
