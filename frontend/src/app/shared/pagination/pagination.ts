import { Component, computed, input, output } from '@angular/core';
import { PageResult } from '../api/page-result';

// The pages of a list the server returns as a PageResult. The page keeps the current page
// number and reads the list again on `pageChanged`.
@Component({
  selector: 'app-pagination',
  styleUrl: './pagination.scss',
  templateUrl: './pagination.html',
})
export class Pagination {
  readonly result = input.required<PageResult<unknown>>();
  readonly page = input.required<number>();
  readonly pageSize = input.required<number>();
  readonly singular = input.required<string>();
  readonly plural = input.required<string>();
  readonly disabled = input(false);

  readonly pageChanged = output<number>();

  protected readonly pageCount = computed(() =>
    Math.max(1, Math.ceil(this.result().totalCount / this.pageSize())),
  );

  // A list can shrink while its page is open, so Previous leads to the last page that still exists.
  protected previous(): void {
    this.pageChanged.emit(Math.min(this.page() - 1, this.pageCount()));
  }

  protected next(): void {
    this.pageChanged.emit(this.page() + 1);
  }
}
