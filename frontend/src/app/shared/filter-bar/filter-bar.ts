import { Component, input, output } from '@angular/core';
import { FieldTree, FormField } from '@angular/forms/signals';

export interface FilterOption {
  value: string;
  label: string;
}

export interface FilterDropdown {
  label: string;
  field: FieldTree<string>;
  options: FilterOption[];
}

// The filters above a list. The page keeps the Signal Form and passes its fields here; the bar
// only says that a value was chosen or that all of them should return to the initial values.
@Component({
  imports: [FormField],
  selector: 'app-filter-bar',
  styleUrl: './filter-bar.scss',
  templateUrl: './filter-bar.html',
})
export class FilterBar {
  readonly searchField = input<FieldTree<string> | null>(null);
  readonly searchLabel = input('Search');
  readonly dropdowns = input<FilterDropdown[]>([]);
  readonly resetDisabled = input(false);
  readonly disabled = input(false);

  readonly filtersChanged = output<void>();
  readonly filtersReset = output<void>();
}
