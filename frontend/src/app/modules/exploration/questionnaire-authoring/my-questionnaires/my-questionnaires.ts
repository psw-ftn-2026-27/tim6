import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { QuestionnaireDto } from '../../api/exploration-api-types';
import { QuestionnaireAuthoring } from '../questionnaire-authoring';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-my-questionnaires',
  styleUrl: './my-questionnaires.scss',
  templateUrl: './my-questionnaires.html',
})
export class MyQuestionnaires {
  private readonly questionnaireAuthoring = inject(QuestionnaireAuthoring);

  protected readonly questionnaires = httpResource<QuestionnaireDto[]>(
    () => '/api/exploration/questionnaires/mine',
  );

  protected readonly form = form(signal({ name: '', description: '' }), (path) => {
    required(path.name, { message: 'Name is required.' });
    required(path.description, { message: 'Description is required.' });
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async create(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.questionnaireAuthoring.create({
        name: this.form.name().value(),
        description: this.form.description().value(),
      });
      this.form().reset({ name: '', description: '' });
      this.questionnaires.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not create the tour survey.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async publish(id: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.questionnaireAuthoring.publish(id);
      this.questionnaires.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not publish the tour survey.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async close(id: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.questionnaireAuthoring.close(id);
      this.questionnaires.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not close the tour survey.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async delete(id: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.questionnaireAuthoring.delete(id);
      this.questionnaires.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not delete the tour survey.'));
    } finally {
      this.pending.set(false);
    }
  }
}
