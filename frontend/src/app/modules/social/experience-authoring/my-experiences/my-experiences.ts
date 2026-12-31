import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { MyExperienceDto, MyExperienceStatisticsDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';

@Component({
  imports: [DatePipe, RouterLink, SocialMenu],
  selector: 'app-my-experiences',
  styleUrl: './my-experiences.scss',
  templateUrl: './my-experiences.html',
})
export class MyExperiences {
  protected readonly auth = inject(Auth);

  protected readonly experiences = httpResource<MyExperienceDto[]>(
    () => '/api/social/experiences/mine',
  );

  protected readonly statistics = httpResource<MyExperienceStatisticsDto>(
    () => '/api/social/experiences/mine/statistics',
  );

  protected readonly ratingRows = computed(() => {
    if (!this.statistics.hasValue()) {
      return [];
    }
    const statistics = this.statistics.value();
    return [...statistics.ratingDistribution].reverse().map((entry) => ({
      rating: entry.rating,
      experienceCount: entry.experienceCount,
      barPercent:
        statistics.experienceCount === 0
          ? 0
          : (entry.experienceCount / statistics.experienceCount) * 100,
    }));
  });
}
