import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { CopyLink } from '../../../../shared/copy-link/copy-link';
import { ExperienceDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';

// The page anyone with the link can open, logged in or not.
@Component({
  imports: [CopyLink, RouterLink, SocialMenu],
  selector: 'app-experience-detail',
  styleUrl: './experience-detail.scss',
  templateUrl: './experience-detail.html',
})
export class ExperienceDetail {
  // A guest cannot open the tour page, so the page offers login and registration instead.
  protected readonly auth = inject(Auth);

  readonly id = input.required<string>();

  protected readonly detail = httpResource<ExperienceDto>(
    () => `/api/social/experiences/${this.id()}`,
  );

  // The server answers 404 when no experience has this id.
  protected readonly notFound = computed(() => {
    const error = this.detail.error();
    return error instanceof HttpErrorResponse && error.status === 404;
  });
}
