import { Component, input, output, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { QuestionForSolvingDto } from '../../api/games-api-types';

// The question of the current episode. It reports the position of the chosen option and keeps the
// choice after a refusal, so the explorer can change it and answer again at once.
@Component({
  imports: [FormField],
  selector: 'app-episode-question',
  styleUrl: './episode-question.scss',
  templateUrl: './episode-question.html',
})
export class EpisodeQuestion {
  readonly question = input.required<QuestionForSolvingDto>();
  readonly disabled = input(false);
  // The server's message when it refused the answer.
  readonly error = input<string | null>(null);

  readonly answered = output<number>();

  // The chosen option index, as the radio button's value.
  protected readonly form = form(signal({ option: '' }), (path) => {
    required(path.option, { message: 'Choose an answer.' });
  });

  protected submit(event: Event): void {
    event.preventDefault();
    if (!this.form().valid() || this.disabled()) {
      return;
    }
    this.answered.emit(Number(this.form.option().value()));
  }
}
