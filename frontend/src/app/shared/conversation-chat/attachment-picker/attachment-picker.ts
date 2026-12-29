import { Component, computed, input, output, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';

export type AttachmentType = 'Tour' | 'Blog';

export interface AttachmentOption {
  id: string;
  name: string;
}

export interface AttachmentSearch {
  type: AttachmentType;
  nameFragment: string;
  page: number;
}

export interface ChosenAttachment {
  type: AttachmentType;
  id: string;
  name: string;
}

@Component({
  selector: 'app-attachment-picker',
  imports: [FormField],
  templateUrl: './attachment-picker.html',
  styleUrl: './attachment-picker.scss',
})
export class AttachmentPicker {
  // One page of results for the last raised search.
  readonly options = input.required<AttachmentOption[]>();
  readonly pageCount = input.required<number>();
  readonly loading = input(false);
  readonly failed = input(false);
  readonly pending = input(false);

  readonly searchOptions = output<AttachmentSearch>();
  readonly choose = output<ChosenAttachment>();
  readonly closePicker = output<void>();

  protected readonly type = signal<AttachmentType>('Tour');
  protected readonly searchLabel = computed(() =>
    this.type() === 'Tour' ? 'Search tours by name' : 'Search blogs by name',
  );
  protected readonly searchForm = form(signal({ name: '' }), (path) => {
    required(path.name, { message: 'Enter a name or part of a name.' });
  });
  // The search whose results are shown; null until the user searches.
  protected readonly submittedSearch = signal<AttachmentSearch | null>(null);

  // Results of the previous kind do not belong to the new one.
  protected chooseType(type: AttachmentType): void {
    if (type === this.type()) return;
    this.type.set(type);
    this.submittedSearch.set(null);
  }

  protected search(event: Event): void {
    event.preventDefault();
    if (!this.searchForm().valid()) return;
    this.showPage({ type: this.type(), nameFragment: this.searchForm.name().value().trim(), page: 1 });
  }

  protected showPage(search: AttachmentSearch): void {
    this.submittedSearch.set(search);
    this.searchOptions.emit(search);
  }
}
