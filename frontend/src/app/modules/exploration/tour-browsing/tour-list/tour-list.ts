import { httpResource } from '@angular/common/http';
import { Component, computed, effect, inject, signal, untracked } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import {
  GeographicMap,
  MapCircle,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  LocationSearchDto,
  TourDifficulty,
  TourDto,
  TourNearLocationDto,
} from '../../api/exploration-api-types';
import { TourBrowsing } from '../tour-browsing';
import { TourCard } from '../tour-card/tour-card';
import { TourNearLocationCard } from '../tour-near-location-card/tour-near-location-card';

@Component({
  imports: [FormField, GeographicMap, RouterLink, TourCard, TourNearLocationCard],
  selector: 'app-tour-list',
  styleUrl: './tour-list.scss',
  templateUrl: './tour-list.html',
})
export class TourList {
  protected readonly auth = inject(Auth);
  private readonly tourBrowsing = inject(TourBrowsing);

  protected readonly isExplorer = computed(
    () => this.auth.user()?.roles.includes('explorer') ?? false,
  );

  protected readonly tours = httpResource<PageResult<TourDto>>(
    () => '/api/exploration/tours/published?page=1&pageSize=20',
  );

  private readonly model = signal({ name: '', difficulty: '' });

  protected readonly form = form(this.model);

  protected readonly visibleTours = computed<TourDto[]>(() => {
    const all = this.tours.value()?.items ?? [];
    const name = this.model().name.toLowerCase();
    const difficulty = this.model().difficulty;
    return all.filter(
      (tour) =>
        tour.name.toLowerCase().includes(name) &&
        (difficulty === '' || tour.difficulty === difficulty),
    );
  });

  // Location search: a section of this page. While it is open, its results replace the grid.
  protected readonly searchOpen = signal(false);

  // The place the tourist clicked on the map; the search is not possible without it.
  protected readonly pin = signal<MapCoordinate | null>(null);

  private readonly searchModel = signal({
    radius: '5',
    easy: false,
    moderate: false,
    hard: false,
    tags: '',
    minPrice: null as number | null,
    maxPrice: null as number | null,
  });

  protected readonly searchForm = form(this.searchModel);

  protected readonly circle = computed<MapCircle | null>(() => {
    const center = this.pin();
    return center === null
      ? null
      : { center, radiusMeters: Number(this.searchModel().radius) * 1000 };
  });

  // The search sent by the last click on Search; a new object on every click, so a repeated
  // search is read (and recorded) again.
  private readonly sentSearch = signal<LocationSearchDto | null>(null);

  protected readonly searchResults = httpResource<PageResult<TourNearLocationDto>>(() => {
    const search = this.sentSearch();
    return search === null
      ? undefined
      : `/api/exploration/tours/published/by-location?${searchParams(search)}`;
  });

  // The server answers 400 for a wrong price range; the message is shown next to the filters.
  protected readonly searchError = computed(() =>
    this.searchResults.error()
      ? serverMessage(this.searchResults.error(), 'Could not search tours. Try again.')
      : null,
  );

  // The results on screen. A failed search leaves the previous results as they were.
  protected readonly shownResults = signal<PageResult<TourNearLocationDto> | null>(null);

  // One pin per result, at the tour's key point nearest to the selected place.
  protected readonly resultPins = computed<MapPin[]>(() =>
    (this.shownResults()?.items ?? []).map((tour) => tour.nearestKeyPoint),
  );

  private handledResults: PageResult<TourNearLocationDto> | null = null;

  constructor() {
    // Each answered search is recorded on the server with its total result count, also when it
    // is 0. Recording is a write outside the component tree that must follow every answer of
    // the query, so it is driven by the resource's value.
    effect(() => {
      if (!this.searchResults.hasValue()) {
        return;
      }
      const results = this.searchResults.value();
      if (results === this.handledResults) {
        return;
      }
      this.handledResults = results;
      const search = untracked(this.sentSearch);
      untracked(() => {
        this.shownResults.set(results);
        if (search !== null) {
          void this.recordSearch(search, results.totalCount);
        }
      });
    });
  }

  protected openSearch(): void {
    this.searchOpen.set(true);
  }

  // Closing starts the next search over and shows the grid of tours again.
  protected closeSearch(): void {
    this.searchOpen.set(false);
    this.pin.set(null);
    this.sentSearch.set(null);
    this.shownResults.set(null);
    this.handledResults = null;
    this.searchForm().reset({
      radius: '5',
      easy: false,
      moderate: false,
      hard: false,
      tags: '',
      minPrice: null,
      maxPrice: null,
    });
  }

  protected search(event: Event): void {
    event.preventDefault();
    const center = this.pin();
    if (center === null) {
      return;
    }
    const filters = this.searchModel();
    this.sentSearch.set({
      latitude: center.latitude,
      longitude: center.longitude,
      radiusKilometers: Number(filters.radius),
      difficulties: this.selectedDifficulties(),
      tags: filters.tags
        .split(',')
        .map((tag) => tag.trim())
        .filter((tag) => tag !== ''),
      minPrice: priceOrNull(filters.minPrice),
      maxPrice: priceOrNull(filters.maxPrice),
    });
  }

  // The tourist does not see the recording, so a failed one is not shown; the search then
  // simply stays unrecorded.
  private async recordSearch(search: LocationSearchDto, resultCount: number): Promise<void> {
    try {
      await this.tourBrowsing.recordSearch({ search, resultCount });
    } catch {
      // Intentionally ignored.
    }
  }

  private selectedDifficulties(): TourDifficulty[] {
    const filters = this.searchModel();
    const difficulties: TourDifficulty[] = [];
    if (filters.easy) {
      difficulties.push('Easy');
    }
    if (filters.moderate) {
      difficulties.push('Moderate');
    }
    if (filters.hard) {
      difficulties.push('Hard');
    }
    return difficulties;
  }
}

// An empty price field means "no limit".
function priceOrNull(price: number | null): number | null {
  return price === null || Number.isNaN(price) ? null : price;
}

// Difficulties and tags are sent as repeated parameters; an unset price is not sent.
function searchParams(search: LocationSearchDto): string {
  const params = new URLSearchParams({
    latitude: String(search.latitude),
    longitude: String(search.longitude),
    radiusKilometers: String(search.radiusKilometers),
    page: '1',
    pageSize: '20',
  });
  for (const difficulty of search.difficulties) {
    params.append('difficulties', difficulty);
  }
  for (const tag of search.tags) {
    params.append('tags', tag);
  }
  if (search.minPrice !== null) {
    params.append('minPrice', String(search.minPrice));
  }
  if (search.maxPrice !== null) {
    params.append('maxPrice', String(search.maxPrice));
  }
  return params.toString();
}
