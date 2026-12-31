import { DatePipe } from '@angular/common';
import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { Auth } from '../../../../core/auth/auth';
import { serverMessage } from '../../../../shared/util/server-message';
import { AudienceOfferDto, MyAudienceDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { AudienceMembership } from '../audience-membership';

@Component({
  imports: [DatePipe, SocialMenu],
  selector: 'app-my-audiences',
  styleUrl: './my-audiences.scss',
  templateUrl: './my-audiences.html',
})
export class MyAudiences {
  private readonly audienceMembership = inject(AudienceMembership);
  protected readonly auth = inject(Auth);

  protected readonly offers = httpResource<AudienceOfferDto[]>(
    () => '/api/social/audiences/offers',
  );
  protected readonly audiences = httpResource<MyAudienceDto[]>(() => '/api/social/audiences/mine');

  protected readonly offersLoadError = computed(() =>
    serverMessage(this.offers.error(), 'Could not load your open offers.'),
  );
  protected readonly audiencesLoadError = computed(() =>
    serverMessage(this.audiences.error(), 'Could not load your audiences.'),
  );

  protected readonly pending = signal(false);
  protected readonly joinedMessage = signal<string | null>(null);
  protected readonly offerError = signal<string | null>(null);
  protected readonly leaveError = signal<string | null>(null);
  protected readonly confirmingAuthorId = signal<string | null>(null);

  protected async join(offer: AudienceOfferDto): Promise<void> {
    this.startCommand();
    try {
      await this.audienceMembership.join(offer.authorId);
      this.joinedMessage.set(`You joined the audience of ${offer.authorEmail ?? offer.authorId}.`);
    } catch (failure) {
      // For a closed offer the server's own message says that it is no longer available.
      this.offerError.set(serverMessage(failure, 'Could not join the audience.'));
    } finally {
      this.finishCommand();
    }
  }

  protected async decline(authorId: string): Promise<void> {
    this.startCommand();
    try {
      await this.audienceMembership.decline(authorId);
    } catch (failure) {
      this.offerError.set(serverMessage(failure, 'Could not decline the offer.'));
    } finally {
      this.finishCommand();
    }
  }

  protected askToLeave(authorId: string): void {
    this.joinedMessage.set(null);
    this.confirmingAuthorId.set(authorId);
  }

  protected async leave(authorId: string): Promise<void> {
    this.startCommand();
    try {
      await this.audienceMembership.leave(authorId);
    } catch (failure) {
      const notMember = failure instanceof HttpErrorResponse && failure.status === 404;
      this.leaveError.set(
        notMember
          ? 'You are no longer a member of this audience.'
          : serverMessage(failure, 'Could not leave the audience.'),
      );
    } finally {
      this.finishCommand();
    }
  }

  private startCommand(): void {
    this.pending.set(true);
    this.joinedMessage.set(null);
    this.offerError.set(null);
    this.leaveError.set(null);
  }

  private finishCommand(): void {
    // A command also fails when the lists are out of date, so they are re-read either way.
    this.offers.reload();
    this.audiences.reload();
    this.confirmingAuthorId.set(null);
    this.pending.set(false);
  }
}
