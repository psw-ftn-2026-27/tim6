import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EmptyState } from '../../../../shared/empty-state/empty-state';
import { ListState } from '../../../../shared/list-state/list-state';
import { serverMessage } from '../../../../shared/util/server-message';
import { TeamSummaryDto } from '../../api/games-api-types';

// The explorer's teams, newest first. An explorer has at most five, so the list is not paged.
@Component({
  imports: [DatePipe, EmptyState, ListState, RouterLink],
  selector: 'app-team-list',
  styleUrl: './team-list.scss',
  templateUrl: './team-list.html',
})
export class TeamList {
  protected readonly teams = httpResource<TeamSummaryDto[]>(() => '/api/games/teams/mine');

  protected readonly loadError = computed(() =>
    this.teams.error() && !this.teams.isLoading()
      ? serverMessage(this.teams.error(), 'Could not load your teams.')
      : null,
  );
}
