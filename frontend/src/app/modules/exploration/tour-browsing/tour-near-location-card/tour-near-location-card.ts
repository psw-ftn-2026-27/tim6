import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TourNearLocationDto } from '../../api/exploration-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-tour-near-location-card',
  styleUrl: './tour-near-location-card.scss',
  templateUrl: './tour-near-location-card.html',
})
export class TourNearLocationCard {
  readonly tour = input.required<TourNearLocationDto>();
}
