import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { ChallengeKind, CompletedChallengeDto } from '../../api/games-api-types';

type CompletedChallengeSort = 'newest' | 'oldest' | 'name' | 'xp';

@Component({
  imports: [DatePipe, FormField, RouterLink],
  selector: 'app-completed-challenge-list',
  styleUrl: './completed-challenge-list.scss',
  templateUrl: './completed-challenge-list.html',
})
export class CompletedChallengeList {
  protected readonly completed = httpResource<CompletedChallengeDto[]>(
    () => '/api/games/completed-challenges',
  );

  // The server returns the whole list, so search, filter and sort run here and combine.
  private readonly model = signal<{
    name: string;
    kind: ChallengeKind | '';
    sort: CompletedChallengeSort;
  }>({ name: '', kind: '', sort: 'newest' });

  protected readonly form = form(this.model);

  protected readonly visibleChallenges = computed<CompletedChallengeDto[]>(() => {
    const all = this.completed.value() ?? [];
    const name = this.model().name.trim().toLowerCase();
    const kind = this.model().kind;
    const sort = this.model().sort;
    const matching = all.filter(
      (challenge) =>
        challenge.name.toLowerCase().includes(name) && (kind === '' || challenge.kind === kind),
    );
    return matching.sort((a, b) => {
      switch (sort) {
        case 'newest':
          return new Date(b.solvedAt).getTime() - new Date(a.solvedAt).getTime();
        case 'oldest':
          return new Date(a.solvedAt).getTime() - new Date(b.solvedAt).getTime();
        case 'name':
          return a.name.localeCompare(b.name);
        case 'xp':
          return b.earnedXp - a.earnedXp;
      }
    });
  });
}
