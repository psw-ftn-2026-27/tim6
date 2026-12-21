import { Component, input, output, signal } from '@angular/core';
import { FormField, form, max, min, required, schema, validate } from '@angular/forms/signals';
import { ChallengeTheme, ThemeAndDurationDto } from '../../api/games-api-types';

export const CHALLENGE_THEMES: ChallengeTheme[] = ['Action', 'Calm', 'Food', 'Sights'];

export const MIN_DURATION_IN_MINUTES = 1;
export const MAX_DURATION_IN_MINUTES = 180;

// The theme and duration while they are being entered: nothing is chosen yet in a new form.
export interface ThemeAndDurationInput {
  theme: ChallengeTheme | '';
  durationInMinutes: number | null;
}

const DURATION_RANGE_MESSAGE = `The duration is between ${MIN_DURATION_IN_MINUTES} and ${MAX_DURATION_IN_MINUTES} minutes.`;

// The rules on the theme and duration, shared by every form that asks for them.
export const themeAndDurationSchema = schema<ThemeAndDurationInput>((path) => {
  required(path.theme, { message: 'Choose a theme.' });
  required(path.durationInMinutes, { message: 'The duration is required.' });
  min(path.durationInMinutes, MIN_DURATION_IN_MINUTES, { message: DURATION_RANGE_MESSAGE });
  max(path.durationInMinutes, MAX_DURATION_IN_MINUTES, { message: DURATION_RANGE_MESSAGE });
  validate(path.durationInMinutes, ({ value }) => {
    const minutes = value();
    return minutes === null || Number.isInteger(minutes)
      ? undefined
      : { kind: 'integer', message: 'The duration is a whole number of minutes.' };
  });
});

// The button and the small form that change only the theme and duration of a challenge that has
// left draft. Used by the quiz card and the location challenge card.
@Component({
  imports: [FormField],
  selector: 'app-theme-and-duration-form',
  styleUrl: './theme-and-duration-form.scss',
  templateUrl: './theme-and-duration-form.html',
})
export class ThemeAndDurationForm {
  readonly challengeId = input.required<string>();
  readonly themeAndDuration = input.required<ThemeAndDurationDto | null>();
  readonly open = input(false);
  readonly pending = input(false);

  readonly openForm = output<void>();
  readonly saveThemeAndDuration = output<ThemeAndDurationDto>();
  readonly cancelForm = output<void>();

  protected readonly themes = CHALLENGE_THEMES;

  protected readonly themeForm = form(
    signal<ThemeAndDurationInput>({ theme: '', durationInMinutes: null }),
    themeAndDurationSchema,
  );

  // The form starts from the saved values each time it is opened.
  protected start(): void {
    const saved = this.themeAndDuration();
    this.themeForm().reset({
      theme: saved?.theme ?? '',
      durationInMinutes: saved?.durationInMinutes ?? null,
    });
    this.openForm.emit();
  }

  protected submit(event: Event): void {
    event.preventDefault();
    const value = this.themeForm().value();
    this.saveThemeAndDuration.emit({
      theme: value.theme as ChallengeTheme,
      durationInMinutes: value.durationInMinutes as number,
    });
  }
}
