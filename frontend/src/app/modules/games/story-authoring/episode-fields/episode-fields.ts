import { Component, computed, input, output } from '@angular/core';
import { FieldTree, FormField, max, min, schema, validate } from '@angular/forms/signals';
import {
  GeographicMap,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { EpisodeContentDto, EpisodeDto, LocationDto, QuestionDto } from '../../api/games-api-types';
import { CoinIcon } from '../../coins/coin-icon/coin-icon';

// The limits only disable the add and remove buttons; the server checks the rules.
const MAX_OPTIONS = 6;
const MIN_OPTIONS = 2;

const PRICE_MESSAGE = 'The price must be a whole number between 1 and 100.';

// An episode while it is being entered. Every part may stay empty in a draft; the question is
// always in the form, and it is sent only when it is filled in.
export interface EpisodeInput {
  title: string;
  storyPart: string;
  location: LocationDto | null;
  question: QuestionDto;
  price: number | null;
}

export const episodeSchema = schema<EpisodeInput>((path) => {
  min(path.price, 1, { message: PRICE_MESSAGE });
  max(path.price, 100, { message: PRICE_MESSAGE });
  validate(path.price, ({ value }) => {
    const price = value();
    return price === null || Number.isInteger(price)
      ? undefined
      : { kind: 'integer', message: PRICE_MESSAGE };
  });
  // A question is saved whole or not at all.
  validate(path.question, ({ value }) =>
    questionEmpty(value()) || questionFilledIn(value())
      ? undefined
      : {
          kind: 'incomplete',
          message: 'Enter the question and every answer, or leave all of them empty.',
        },
  );
});

// A new question starts with two empty answers, the first one marked correct, so it always has
// exactly one correct answer.
export function emptyEpisode(): EpisodeInput {
  return {
    title: '',
    storyPart: '',
    location: null,
    question: {
      text: '',
      options: [
        { text: '', isCorrect: true },
        { text: '', isCorrect: false },
      ],
    },
    price: null,
  };
}

// The form filled with a saved episode.
export function toEpisodeInput(episode: EpisodeDto): EpisodeInput {
  return {
    title: episode.title ?? '',
    storyPart: episode.storyPart ?? '',
    location: episode.location,
    question: episode.question ?? emptyEpisode().question,
    price: episode.price,
  };
}

// The first episode is free, so it is sent without a price.
export function toEpisodeContentDto(value: EpisodeInput, isFirst: boolean): EpisodeContentDto {
  return {
    title: value.title.trim() === '' ? null : value.title,
    storyPart: value.storyPart.trim() === '' ? null : value.storyPart,
    location: value.location,
    question: questionEmpty(value.question) ? null : value.question,
    price: isFirst ? null : value.price,
  };
}

function questionEmpty(question: QuestionDto): boolean {
  return (
    question.text.trim() === '' && question.options.every((option) => option.text.trim() === '')
  );
}

function questionFilledIn(question: QuestionDto): boolean {
  return (
    question.text.trim() !== '' && question.options.every((option) => option.text.trim() !== '')
  );
}

// The fields of one episode. The page keeps the Signal Form and passes its field tree here; this
// component only reports the clicks that are not typed text.
@Component({
  host: { class: 'stack' },
  imports: [CoinIcon, FormField, GeographicMap],
  selector: 'app-episode-fields',
  styleUrl: './episode-fields.scss',
  templateUrl: './episode-fields.html',
})
export class EpisodeFields {
  readonly fields = input.required<FieldTree<EpisodeInput>>();
  // The first episode has no price field, because it is free.
  readonly isFirst = input(false);
  readonly disabled = input(false);

  readonly locationSelected = output<MapCoordinate>();
  readonly optionAdded = output<void>();
  readonly optionRemoved = output<number>();
  readonly optionMarkedCorrect = output<number>();

  protected readonly canAddOption = computed(
    () => this.fields().question.options().value().length < MAX_OPTIONS,
  );
  protected readonly canRemoveOption = computed(
    () => this.fields().question.options().value().length > MIN_OPTIONS,
  );

  protected readonly pins = computed<MapPin[]>(() => {
    const location = this.fields().location().value();
    return location === null ? [] : [location];
  });
}
