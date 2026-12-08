import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { PublishedQuestionnaireDto } from '../../api/exploration-api-types';

const PAGE_SIZE = 10;

@Component({
  imports: [RouterLink],
  selector: 'app-open-questionnaires',
  styleUrl: './open-questionnaires.scss',
  templateUrl: './open-questionnaires.html',
})
export class OpenQuestionnaires {
  // The page of the list; it starts over on every visit.
  protected readonly page = signal(1);

  protected readonly questionnaires = httpResource<PageResult<PublishedQuestionnaireDto>>(
    () => `/api/exploration/questionnaires/published?page=${this.page()}&pageSize=${PAGE_SIZE}`,
  );

  protected readonly pageCount = computed(() => {
    const totalCount = this.questionnaires.value()?.totalCount ?? 0;
    return Math.max(1, Math.ceil(totalCount / PAGE_SIZE));
  });

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }
}
