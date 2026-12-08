import { Component, computed, input, output, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import {
  GeographicMap,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import {
  QuestionnaireAnswerDto,
  SaveQuestionnaireAnswerDto,
  TourDifficulty,
  TransportMode,
} from '../../api/exploration-api-types';

const EMPTY_FORM = {
  easy: false,
  moderate: false,
  hard: false,
  tags: '',
  transport: '' as TransportMode | '',
};

// The tourist's answer to one tour survey: the saved answer with Edit and Delete, or the form
// for a new answer or for editing the saved one. The page sends the commands; the form stays
// filled until the page shows the saved answer again.
@Component({
  imports: [FormField, GeographicMap],
  selector: 'app-questionnaire-answer',
  styleUrl: './questionnaire-answer.scss',
  templateUrl: './questionnaire-answer.html',
})
export class QuestionnaireAnswer {
  // The saved answer, or null while the tourist has none.
  readonly answer = input.required<QuestionnaireAnswerDto | null>();
  // True while the tourist edits the saved answer.
  readonly editing = input(false);
  readonly pending = input(false);

  readonly send = output<SaveQuestionnaireAnswerDto>();
  readonly startEdit = output<void>();
  readonly cancelEdit = output<void>();
  readonly delete = output<void>();

  protected readonly form = form(signal({ ...EMPTY_FORM }));

  // The location chosen on the map, or null before a click.
  protected readonly location = signal<MapCoordinate | null>(null);

  // The chosen location is drawn as a pin, so the saved location is visible while editing.
  protected readonly pins = computed<MapPin[]>(() => {
    const location = this.location();
    return location === null ? [] : [location];
  });

  protected readonly difficulties = computed<TourDifficulty[]>(() => {
    const difficulties: TourDifficulty[] = [];
    if (this.form.easy().value()) {
      difficulties.push('Easy');
    }
    if (this.form.moderate().value()) {
      difficulties.push('Moderate');
    }
    if (this.form.hard().value()) {
      difficulties.push('Hard');
    }
    return difficulties;
  });

  protected readonly tags = computed<string[]>(() =>
    this.form
      .tags()
      .value()
      .split(',')
      .map((tag) => tag.trim())
      .filter((tag) => tag !== ''),
  );

  protected readonly canSend = computed(
    () => this.difficulties().length > 0 && this.tags().length > 0 && this.location() !== null,
  );

  // Fills the form with the saved answer; sending it then edits that answer.
  protected openEdit(answer: QuestionnaireAnswerDto): void {
    this.form().reset({
      easy: answer.difficulties.includes('Easy'),
      moderate: answer.difficulties.includes('Moderate'),
      hard: answer.difficulties.includes('Hard'),
      tags: answer.tags.join(', '),
      transport: answer.transport ?? '',
    });
    this.location.set(answer.location);
    this.startEdit.emit();
  }

  // Once the answer is deleted, the page shows the form again, and it must be empty.
  protected deleteAnswer(): void {
    this.form().reset({ ...EMPTY_FORM });
    this.location.set(null);
    this.delete.emit();
  }

  protected submit(event: Event): void {
    event.preventDefault();
    const location = this.location();
    if (location === null) {
      return;
    }
    const transport = this.form.transport().value();
    this.send.emit({
      difficulties: this.difficulties(),
      tags: this.tags(),
      location,
      transport: transport === '' ? null : transport,
    });
  }
}
