import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { serverMessage } from '../../../../shared/util/server-message';
import { AudienceOverviewDto } from '../../api/social-api-types';
import { AudienceCircles } from '../audience-circles/audience-circles';
import { AudienceSummary } from '../audience-summary/audience-summary';
import { MemberDetails } from '../member-details/member-details';

@Component({
  imports: [AudienceCircles, AudienceSummary, MemberDetails],
  selector: 'app-my-audience',
  styleUrl: './my-audience.scss',
  templateUrl: './my-audience.html',
})
export class MyAudience {
  protected readonly overview = httpResource<AudienceOverviewDto>(
    () => '/api/social/audiences/overview',
  );
  protected readonly loadError = computed(() =>
    serverMessage(this.overview.error(), 'Could not load your audience.'),
  );

  protected readonly selectedMemberId = signal<string | null>(null);

  // The members arrive with their completed tours, so selecting one needs no new request.
  protected readonly selectedMember = computed(() => {
    const members = this.overview.hasValue() ? this.overview.value().members : [];
    return members.find((member) => member.touristId === this.selectedMemberId()) ?? null;
  });
}
