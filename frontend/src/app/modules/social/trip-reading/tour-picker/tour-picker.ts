import { Component, computed, input, output } from '@angular/core';
import { AvailableTourDto } from '../../api/social-api-types';

@Component({
  selector: 'app-tour-picker',
  styleUrl: './tour-picker.scss',
  templateUrl: './tour-picker.html',
})
export class TourPicker {
  readonly tours = input.required<AvailableTourDto[]>();
  readonly loading = input(false);
  readonly failed = input(false);
  // The tour whose key points the page shows on its map; choosing one sends nothing yet.
  readonly selectedTour = input<AvailableTourDto | null>(null);
  readonly pending = input(false);
  readonly error = input<string | null>(null);

  readonly tourSelected = output<string>();
  readonly propose = output<string>();
  readonly closed = output<void>();

  // A tour that is already proposed can be looked at, but not proposed again (P4).
  protected readonly canPropose = computed(() => {
    const tour = this.selectedTour();
    return tour !== null && !tour.isProposed && !this.pending();
  });

  protected proposeSelected(): void {
    const tour = this.selectedTour();
    if (tour !== null) {
      this.propose.emit(tour.tourId);
    }
  }
}
