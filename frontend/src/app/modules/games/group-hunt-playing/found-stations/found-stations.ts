import { Component, computed, input } from '@angular/core';
import { FoundStationDto } from '../../api/games-api-types';

// The photos of the stations the group found, the newest first.
@Component({
  selector: 'app-found-stations',
  styleUrl: './found-stations.scss',
  templateUrl: './found-stations.html',
})
export class FoundStations {
  readonly stations = input.required<FoundStationDto[]>();

  protected readonly newestFirst = computed(() =>
    [...this.stations()].sort((first, second) => second.number - first.number),
  );
}
