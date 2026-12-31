import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { EmptyState } from '../../../../shared/empty-state/empty-state';
import { ListState } from '../../../../shared/list-state/list-state';
import { Pagination } from '../../../../shared/pagination/pagination';
import { serverMessage } from '../../../../shared/util/server-message';
import { CoinBalanceDto, CoinChangeDto } from '../../api/games-api-types';
import { CoinIcon } from '../coin-icon/coin-icon';

// The explorer's Game coins: the balance and its changes, the newest first, a page at a time.
@Component({
  imports: [CoinIcon, DatePipe, EmptyState, ListState, Pagination, RouterLink],
  selector: 'app-coin-history',
  styleUrl: './coin-history.scss',
  templateUrl: './coin-history.html',
})
export class CoinHistory {
  protected readonly page = signal(1);
  protected readonly pageSize = 20;

  // A failed request shows no balance, and the rest of the page stays.
  protected readonly balance = httpResource<CoinBalanceDto>(() => '/api/games/coins/balance');

  protected readonly changes = httpResource<PageResult<CoinChangeDto>>(
    () => `/api/games/coins/history?page=${this.page()}&pageSize=${this.pageSize}`,
  );

  // While another page loads, the previous list stays on the screen.
  private readonly previousChanges = signal<PageResult<CoinChangeDto> | null>(null);
  protected readonly displayedChanges = computed(() => {
    if (this.changes.hasValue()) {
      return this.changes.value();
    }
    return this.changes.isLoading() ? this.previousChanges() : null;
  });
  protected readonly loadError = computed(() =>
    this.changes.error() && !this.changes.isLoading()
      ? serverMessage(this.changes.error(), 'The coin history could not be loaded.')
      : null,
  );

  // The resource drops its list when the address changes, so the shown one is remembered first.
  protected changePage(page: number): void {
    const changes = this.displayedChanges();
    this.previousChanges.set(changes !== null && changes.items.length > 0 ? changes : null);
    this.page.set(page);
  }

  protected tryAgain(): void {
    this.previousChanges.set(null);
    this.balance.reload();
    this.changes.reload();
  }
}
