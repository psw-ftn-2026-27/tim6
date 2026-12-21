import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import {
  GeographicMap,
  MapCircle,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  SpotCategory,
  SpotSuggestionStatus,
  SpotSuggestionSummaryDto,
} from '../../api/games-api-types';
import { SuggestionRow } from '../suggestion-row/suggestion-row';

const PAGE_SIZE = 20;

// The radius from the dropdown, in meters, or no limit, when the point only orders the list.
type RadiusChoice = '500' | '1000' | '5000' | 'none';

interface SuggestionFilter {
  searchTerm: string;
  category: SpotCategory | '';
  status: SpotSuggestionStatus | '';
  submittedFrom: string;
  submittedTo: string;
  radius: RadiusChoice;
}

// The administrator's list of all spot suggestions. The filters, the point and the page start
// over on every visit, so after a decision the list shows the pending suggestions again.
@Component({
  imports: [FormField, GeographicMap, RouterLink, SuggestionRow],
  selector: 'app-spot-suggestion-list',
  styleUrl: './spot-suggestion-list.scss',
  templateUrl: './spot-suggestion-list.html',
})
export class SpotSuggestionList {
  private readonly filterModel = signal<SuggestionFilter>({
    searchTerm: '',
    category: '',
    status: 'Pending',
    submittedFrom: '',
    submittedTo: '',
    radius: '500',
  });

  protected readonly filterForm = form(this.filterModel);

  // The point chosen on the map; it draws the circle and orders the list by distance.
  protected readonly point = signal<MapCoordinate | null>(null);
  protected readonly page = signal(1);

  // The list is paged, so the server filters and orders it. Every change of a filter, the
  // point or the page changes the address, so the resource reads the list again.
  protected readonly suggestions = httpResource<PageResult<SpotSuggestionSummaryDto>>(
    () => `/api/games/spot-suggestions?${this.searchParams()}`,
  );

  protected readonly loadError = computed(() =>
    this.suggestions.error()
      ? serverMessage(this.suggestions.error(), 'Spot suggestions could not be loaded.')
      : null,
  );

  protected readonly pageCount = computed(() => {
    const totalCount = this.suggestions.hasValue() ? this.suggestions.value().totalCount : 0;
    return Math.max(1, Math.ceil(totalCount / PAGE_SIZE));
  });

  // Pins of the current page only; they have no id, so a row opens the detail. The selected
  // point is drawn as a pin of its own, so clearing it removes it from the map too.
  protected readonly pins = computed<MapPin[]>(() => {
    const results = this.suggestions.hasValue() ? this.suggestions.value().items : [];
    const point = this.point();
    const pins: MapPin[] = results.map((suggestion) => suggestion.location);
    return point === null ? pins : [...pins, point];
  });

  protected readonly circle = computed<MapCircle | null>(() => {
    const center = this.point();
    const radius = this.filterModel().radius;
    return center === null || radius === 'none' ? null : { center, radiusMeters: Number(radius) };
  });

  // A new filter or point shows the list from its first page.
  protected filterChanged(): void {
    this.page.set(1);
  }

  protected selectPoint(coordinate: MapCoordinate): void {
    this.point.set(coordinate);
    this.page.set(1);
  }

  // Without a point the list is no longer limited to an area and is sorted by date again.
  protected clearPoint(): void {
    this.point.set(null);
    this.page.set(1);
  }

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }

  // Only the filters that are set are sent; the server treats a missing one as no filter.
  private searchParams(): string {
    const filter = this.filterModel();
    const params = new URLSearchParams({
      page: String(this.page()),
      pageSize: String(PAGE_SIZE),
      sort: this.point() === null ? 'Newest' : 'Distance',
    });
    appendIfSet(params, 'searchTerm', filter.searchTerm.trim());
    appendIfSet(params, 'category', filter.category);
    appendIfSet(params, 'status', filter.status);
    appendIfSet(params, 'submittedFrom', startOfDayUtc(filter.submittedFrom));
    appendIfSet(params, 'submittedTo', endOfDayUtc(filter.submittedTo));
    this.appendPoint(params, filter.radius);
    return params.toString();
  }

  private appendPoint(params: URLSearchParams, radius: RadiusChoice): void {
    const point = this.point();
    if (point === null) {
      return;
    }
    params.append('latitude', String(point.latitude));
    params.append('longitude', String(point.longitude));
    if (radius !== 'none') {
      params.append('radiusInMeters', radius);
    }
  }
}

function appendIfSet(params: URLSearchParams, name: string, value: string): void {
  if (value !== '') {
    params.append(name, value);
  }
}

// The date fields hold a local calendar day; the period includes the whole of both days.
function startOfDayUtc(day: string): string {
  return day === '' ? '' : new Date(`${day}T00:00:00`).toISOString();
}

function endOfDayUtc(day: string): string {
  return day === '' ? '' : new Date(`${day}T23:59:59.999`).toISOString();
}
