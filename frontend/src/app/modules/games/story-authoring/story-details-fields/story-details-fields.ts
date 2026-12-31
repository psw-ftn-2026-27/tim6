import { Component, input } from '@angular/core';
import {
  FieldTree,
  FormField,
  max,
  maxLength,
  min,
  pattern,
  required,
  schema,
  validate,
} from '@angular/forms/signals';
import { StoryDetailsDto } from '../../api/games-api-types';

// The basic data of a story while it is being entered; an empty final text is allowed in a draft.
export interface StoryDetailsInput {
  name: string;
  xp: number;
  releaseGapInDays: number;
  finalText: string;
}

export const EMPTY_STORY_DETAILS: StoryDetailsInput = {
  name: '',
  xp: 1,
  releaseGapInDays: 3,
  finalText: '',
};

const XP_MESSAGE = 'XP must be a whole number between 1 and 100.';
const GAP_MESSAGE = 'The gap must be a whole number of days between 0 and 30.';

// The rules on the basic data, shared by the create form and the edit section.
export const storyDetailsSchema = schema<StoryDetailsInput>((path) => {
  // required rejects only an empty value; pattern also rejects one made of spaces only.
  required(path.name, { message: 'Name is required.' });
  pattern(path.name, /\S/, { message: 'Name is required.' });
  maxLength(path.name, 200, { message: 'Name can have at most 200 characters.' });
  required(path.xp, { message: XP_MESSAGE });
  min(path.xp, 1, { message: XP_MESSAGE });
  max(path.xp, 100, { message: XP_MESSAGE });
  validate(path.xp, ({ value }) =>
    value() % 1 === 0 ? undefined : { kind: 'integer', message: XP_MESSAGE },
  );
  required(path.releaseGapInDays, { message: GAP_MESSAGE });
  min(path.releaseGapInDays, 0, { message: GAP_MESSAGE });
  max(path.releaseGapInDays, 30, { message: GAP_MESSAGE });
  validate(path.releaseGapInDays, ({ value }) =>
    value() % 1 === 0 ? undefined : { kind: 'integer', message: GAP_MESSAGE },
  );
});

export function toStoryDetailsDto(value: StoryDetailsInput): StoryDetailsDto {
  return { ...value, finalText: value.finalText.trim() === '' ? null : value.finalText };
}

// The fields of a story's basic data. The page keeps the Signal Form and passes its field tree here.
@Component({
  host: { class: 'stack' },
  imports: [FormField],
  selector: 'app-story-details-fields',
  styleUrl: './story-details-fields.scss',
  templateUrl: './story-details-fields.html',
})
export class StoryDetailsFields {
  readonly fields = input.required<FieldTree<StoryDetailsInput>>();
}
