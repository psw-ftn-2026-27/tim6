import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { ChallengeStatus, GroupHuntSummaryDto } from '../../api/games-api-types';
import { GroupHuntAction, GroupHuntCard } from '../group-hunt-card/group-hunt-card';
import { GroupHuntAuthoring } from '../group-hunt-authoring';

type GroupHuntSort = 'newest' | 'oldest' | 'name' | 'xp';

// The administrator's list of group hunts, with the actions on their status.
@Component({
  imports: [FormField, GroupHuntCard, RouterLink],
  selector: 'app-group-hunt-list',
  styleUrl: './group-hunt-list.scss',
  templateUrl: './group-hunt-list.html',
})
export class GroupHuntList {
  private readonly groupHuntAuthoring = inject(GroupHuntAuthoring);

  protected readonly hunts = httpResource<GroupHuntSummaryDto[]>(() => '/api/games/group-hunts');

  // The server returns the whole list, so search, status filter and sort run here and combine.
  private readonly filterModel = signal<{
    name: string;
    status: ChallengeStatus | '';
    sort: GroupHuntSort;
  }>({ name: '', status: '', sort: 'newest' });

  protected readonly filterForm = form(this.filterModel);

  protected readonly visibleHunts = computed<GroupHuntSummaryDto[]>(() => {
    const all = this.hunts.hasValue() ? this.hunts.value() : [];
    const name = this.filterModel().name.trim().toLowerCase();
    const status = this.filterModel().status;
    const sort = this.filterModel().sort;
    const matching = all.filter(
      (hunt) => hunt.name.toLowerCase().includes(name) && (status === '' || hunt.status === status),
    );
    return matching.sort((a, b) => {
      switch (sort) {
        case 'newest':
          return new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime();
        case 'oldest':
          return new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime();
        case 'name':
          return a.name.localeCompare(b.name);
        case 'xp':
          return b.xp - a.xp;
      }
    });
  });

  protected readonly confirmingHuntId = signal<string | null>(null);
  protected readonly confirmingAction = signal<GroupHuntAction | null>(null);
  protected readonly pending = signal(false);
  // The refusal is shown on the card where the action was clicked.
  protected readonly errorHuntId = signal<string | null>(null);
  protected readonly error = signal<string | null>(null);

  protected startAction(huntId: string, action: GroupHuntAction): void {
    this.errorHuntId.set(null);
    this.error.set(null);
    this.confirmingHuntId.set(huntId);
    this.confirmingAction.set(action);
  }

  protected cancelAction(): void {
    this.confirmingHuntId.set(null);
    this.confirmingAction.set(null);
  }

  protected async runAction(huntId: string, action: GroupHuntAction): Promise<void> {
    this.pending.set(true);
    this.errorHuntId.set(null);
    this.error.set(null);
    try {
      switch (action) {
        case 'publish':
        case 'republish':
          await this.groupHuntAuthoring.publish(huntId);
          break;
        case 'retire':
          await this.groupHuntAuthoring.retire(huntId);
          break;
        case 'archive':
          await this.groupHuntAuthoring.archive(huntId);
          break;
        case 'delete':
          await this.groupHuntAuthoring.delete(huntId);
          break;
      }
    } catch (failure) {
      this.errorHuntId.set(huntId);
      this.error.set(serverMessage(failure, 'The action was not completed.'));
    } finally {
      this.cancelAction();
      this.pending.set(false);
      // Read again after a refusal too, so the list shows each hunt's current state.
      this.hunts.reload();
    }
  }
}
