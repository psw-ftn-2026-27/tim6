import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormField, form, min, required } from '@angular/forms/signals';
import { Router } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  DemandTourSuggestionDto,
  DemandZonePositionDto,
  TourDifficulty,
  TourSuggestionDto,
} from '../../api/exploration-api-types';
import { TourAuthoring } from '../tour-authoring';

@Component({
  imports: [FormField],
  selector: 'app-create-tour',
  styleUrl: './create-tour.scss',
  templateUrl: './create-tour.html',
})
export class CreateTour {
  private readonly tourAuthoring = inject(TourAuthoring);
  private readonly router = inject(Router);

  // The tour survey id from the route /exploration/create/:questionnaireId; absent on /exploration/create.
  readonly questionnaireId = input<string>();

  // The tour suggestion of that survey; the server answers 400 with fewer than five answers
  // and 404 for a missing or foreign survey. Not read on /exploration/create.
  protected readonly suggestion = httpResource<TourSuggestionDto>(() => {
    const questionnaireId = this.questionnaireId();
    return questionnaireId === undefined
      ? undefined
      : `/api/exploration/questionnaires/${questionnaireId}/tour-suggestion`;
  });
  protected readonly suggestionError = computed(() =>
    this.suggestion.error()
      ? serverMessage(this.suggestion.error(), 'Could not read the tour suggestion.')
      : null,
  );

  // The demand zone and period from the query parameters of /exploration/create?row&column&from&to,
  // set by the "Create tour" link of the demand insight page; absent otherwise.
  readonly row = input<string>();
  readonly column = input<string>();
  readonly from = input<string>();
  readonly to = input<string>();

  // The zone the tour is created from, sent with the create command; null without a zone.
  private readonly demandZone = computed<DemandZonePositionDto | null>(() => {
    const row = this.row();
    const column = this.column();
    return row === undefined || column === undefined
      ? null
      : { row: Number(row), column: Number(column) };
  });

  // The suggestion of that zone for the period; the server answers 400 for a period that
  // starts after it ends. Not read without a zone and a period.
  protected readonly zoneSuggestion = httpResource<DemandTourSuggestionDto>(() => {
    const zone = this.demandZone();
    const from = this.from();
    const to = this.to();
    return zone === null || from === undefined || to === undefined
      ? undefined
      : `/api/exploration/demand/zones/${zone.row}/${zone.column}/tour-suggestion?from=${from}&to=${to}`;
  });
  protected readonly zoneSuggestionError = computed(() =>
    this.zoneSuggestion.error()
      ? serverMessage(this.zoneSuggestion.error(), 'Could not read the zone suggestion.')
      : null,
  );

  protected readonly form = form(
    signal({
      name: '',
      description: '',
      difficulty: 'Easy' as TourDifficulty,
      tags: '',
      groupSizeMin: 1,
      groupSizeMax: 10,
    }),
    (path) => {
      required(path.name, { message: 'Name is required.' });
      required(path.description, { message: 'Description is required.' });
      required(path.groupSizeMin, { message: 'Group size from is required.' });
      min(path.groupSizeMin, 1, { message: 'Group size from must be at least 1.' });
      required(path.groupSizeMax, { message: 'Group size to is required.' });
      min(path.groupSizeMax, 1, { message: 'Group size to must be at least 1.' });
    },
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // Fills difficulty and tags from the suggestion; the author's other fields stay as they are.
  protected useSuggestion(suggestion: TourSuggestionDto): void {
    this.form().reset({
      ...this.form().value(),
      difficulty: suggestion.difficulty,
      tags: suggestion.tags.join(', '),
    });
  }

  // Fills only the parts the zone suggestion has: an empty difficulty or tag list keeps the
  // author's value.
  protected useZoneSuggestion(suggestion: DemandTourSuggestionDto): void {
    const value = this.form().value();
    this.form().reset({
      ...value,
      difficulty: suggestion.difficulty ?? value.difficulty,
      tags: suggestion.tags.length > 0 ? suggestion.tags.join(', ') : value.tags,
    });
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.error.set(null);
    try {
      const demandZone = this.demandZone();
      const tour = await this.tourAuthoring.create({
        name: this.form.name().value(),
        description: this.form.description().value(),
        difficulty: this.form.difficulty().value(),
        tags: this.form
          .tags()
          .value()
          .split(',')
          .map((tag) => tag.trim())
          .filter((tag) => tag !== ''),
        recommendedGroupSize: {
          min: this.form.groupSizeMin().value(),
          max: this.form.groupSizeMax().value(),
        },
        questionnaireId: this.questionnaireId() ?? null,
        demandZone,
      });
      // A tour from a demand zone goes straight to its key points, where the map shows the zone.
      if (demandZone !== null) {
        await this.router.navigate(['/exploration/mine', tour.id, 'key-points']);
      } else {
        await this.router.navigate(['/exploration/mine']);
      }
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not create the tour.'));
    } finally {
      this.pending.set(false);
    }
  }
}
