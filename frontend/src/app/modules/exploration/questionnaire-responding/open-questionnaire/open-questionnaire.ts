import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { OpenQuestionnaireDto, SaveQuestionnaireAnswerDto } from '../../api/exploration-api-types';
import { QuestionnaireAnswer } from '../questionnaire-answer/questionnaire-answer';
import { QuestionnaireResponding } from '../questionnaire-responding';

@Component({
  imports: [QuestionnaireAnswer, RouterLink],
  selector: 'app-open-questionnaire',
  styleUrl: './open-questionnaire.scss',
  templateUrl: './open-questionnaire.html',
})
export class OpenQuestionnaire {
  private readonly questionnaireResponding = inject(QuestionnaireResponding);

  // The tour survey id from the route /exploration/open-questionnaires/:id.
  readonly id = input.required<string>();

  // The survey with the tourist's own answer; the server answers 404 when it is not published.
  protected readonly questionnaire = httpResource<OpenQuestionnaireDto>(
    () => `/api/exploration/questionnaires/published/${this.id()}`,
  );

  protected readonly loadError = computed(() =>
    this.questionnaire.error()
      ? serverMessage(this.questionnaire.error(), 'The tour survey was not found.')
      : null,
  );

  // True while the tourist edits the answer they already sent.
  protected readonly editing = signal(false);
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected startEdit(): void {
    this.error.set(null);
    this.editing.set(true);
  }

  // Back to showing the saved answer, without asking the server.
  protected cancelEdit(): void {
    this.error.set(null);
    this.editing.set(false);
  }

  protected async send(dto: SaveQuestionnaireAnswerDto): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      if (this.editing()) {
        await this.questionnaireResponding.update(this.id(), dto);
      } else {
        await this.questionnaireResponding.submit(this.id(), dto);
      }
      this.editing.set(false);
      this.questionnaire.reload();
    } catch (failure) {
      // The form stays filled, so the tourist can try again.
      this.error.set(serverMessage(failure, 'Could not send your answer.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async delete(): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.questionnaireResponding.delete(this.id());
      this.questionnaire.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not delete your answer.'));
    } finally {
      this.pending.set(false);
    }
  }
}
