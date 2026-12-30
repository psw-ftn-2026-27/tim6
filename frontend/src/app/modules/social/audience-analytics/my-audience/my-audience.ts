import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, required, validate } from '@angular/forms/signals';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  AnnounceableTourDto,
  AudienceOverviewDto,
  MyAnnouncementDto,
} from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { AnnouncementList } from '../announcement-list/announcement-list';
import { AudienceAnalytics } from '../audience-analytics';
import { AudienceCircles } from '../audience-circles/audience-circles';
import { AudienceSummary } from '../audience-summary/audience-summary';
import { MemberDetails } from '../member-details/member-details';

const PAGE_SIZE = 20;

@Component({
  imports: [
    AnnouncementList,
    AudienceCircles,
    AudienceSummary,
    FormField,
    MemberDetails,
    SocialMenu,
  ],
  selector: 'app-my-audience',
  styleUrl: './my-audience.scss',
  templateUrl: './my-audience.html',
})
export class MyAudience {
  private readonly audienceAnalytics = inject(AudienceAnalytics);
  protected readonly auth = inject(Auth);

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

  // Null while the audience is not known: before it loads and after a failed load.
  protected readonly memberCount = computed(() =>
    this.overview.hasValue() ? this.overview.value().memberCount : null,
  );

  protected readonly page = signal(1);
  protected readonly announcements = httpResource<PageResult<MyAnnouncementDto>>(
    () => `/api/social/audiences/announcements/mine?page=${this.page()}&pageSize=${PAGE_SIZE}`,
  );
  protected readonly announcementsError = computed(() =>
    serverMessage(this.announcements.error(), 'Could not load your announcements.'),
  );
  protected readonly pageCount = computed(() => {
    const totalCount = this.announcements.hasValue() ? this.announcements.value().totalCount : 0;
    return Math.max(1, Math.ceil(totalCount / PAGE_SIZE));
  });

  protected readonly formOpen = signal(false);

  // Without an address nothing is requested, so the tours are read each time the form opens.
  protected readonly tours = httpResource<AnnounceableTourDto[]>(() =>
    this.formOpen() ? '/api/social/audiences/announcements/announceable-tours' : undefined,
  );
  protected readonly toursError = computed(() =>
    serverMessage(this.tours.error(), 'Could not load your tours.'),
  );

  // The text is required and may not be only spaces.
  protected readonly form = form(signal({ tourId: '', text: '' }), (path) => {
    required(path.tourId, { message: 'Choose a tour.' });
    validate(path.text, ({ value }) =>
      value().trim() === '' ? { kind: 'emptyText', message: 'Enter a text.' } : null,
    );
  });

  protected readonly pending = signal(false);
  protected readonly announceError = signal<string | null>(null);

  // The number of members who received the announcement just sent, for the confirmation.
  protected readonly sentCount = signal<number | null>(null);

  protected openForm(): void {
    this.form().reset({ tourId: '', text: '' });
    this.announceError.set(null);
    this.sentCount.set(null);
    this.formOpen.set(true);
  }

  protected async announce(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.form().valid() || this.pending()) {
      return;
    }
    this.pending.set(true);
    this.announceError.set(null);
    try {
      this.sentCount.set(await this.audienceAnalytics.announce(this.form().value()));
      this.formOpen.set(false);
      // The new announcement is the first one on the first page.
      this.page.set(1);
      this.announcements.reload();
    } catch (failure) {
      this.announceError.set(serverMessage(failure, 'Could not send the announcement.'));
      // The tours or the audience may have changed in the meantime, so both are re-read. The
      // chosen tour may be gone from the new list, so it is chosen again; the text stays.
      this.form.tourId().value.set('');
      this.tours.reload();
      this.overview.reload();
    } finally {
      this.pending.set(false);
    }
  }

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }
}
