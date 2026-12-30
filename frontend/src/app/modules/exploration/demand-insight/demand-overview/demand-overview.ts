import { httpResource } from '@angular/common/http';
import { Component, computed, effect, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import {
  GeographicMap,
  MapBounds,
  MapCircle,
  MapCoordinate,
  MapZone,
} from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  DemandSummaryDto,
  DemandZoneDto,
  HighlightedZoneDto,
  ZoneDemandDto,
} from '../../api/exploration-api-types';
import { DemandSummary } from '../demand-summary/demand-summary';

// What a click on the map does: choose the center of an area, or open a highlighted zone.
type ClickMode = 'area' | 'zone';

// The author's demand insight: highlighted zones on the map for the chosen period, the
// analytics of a chosen area and the details of a chosen zone, all on this page.
@Component({
  imports: [DemandSummary, FormField, GeographicMap, RouterLink],
  selector: 'app-demand-overview',
  styleUrl: './demand-overview.scss',
  templateUrl: './demand-overview.html',
})
export class DemandOverview {
  // The date fields hold "yyyy-MM-dd", the format the server reads; the last day is included.
  private readonly model = signal({
    from: '',
    to: '',
    mode: 'zone' as ClickMode,
    radius: '5',
  });

  protected readonly form = form(this.model);

  // The visible part of the map, as the map reports it; the zones are read only for it.
  private readonly bounds = signal<MapBounds | null>(null);

  // The place the author clicked in area mode.
  protected readonly areaCenter = signal<MapCoordinate | null>(null);

  // The zone the author clicked in zone mode. It stays chosen when the period changes.
  protected readonly selectedZone = signal<DemandZoneDto | null>(null);

  // The period as query parameters, or null while one of the dates is not chosen.
  protected readonly period = computed(() => {
    const { from, to } = this.model();
    return from === '' || to === '' ? null : `from=${from}&to=${to}`;
  });

  // Every change of the period or the visible part changes the address, so the zones are read
  // again.
  protected readonly zones = httpResource<HighlightedZoneDto[]>(() => {
    const period = this.period();
    const bounds = this.bounds();
    if (period === null || bounds === null) {
      return undefined;
    }
    const { south, west, north, east } = bounds;
    return `/api/exploration/demand/zones?${period}&south=${south}&west=${west}&north=${north}&east=${east}`;
  });

  // The server answers 400 for a period that starts after it ends; the message is shown next
  // to the period.
  protected readonly periodError = computed(() =>
    this.zones.error()
      ? serverMessage(this.zones.error(), 'Could not load the highlighted zones.')
      : null,
  );

  // The zones on the map. A failed read leaves the previous zones as they were.
  private readonly shownZones = signal<HighlightedZoneDto[]>([]);

  protected readonly mapZones = computed<MapZone[]>(() => {
    const zones = this.period() === null ? [] : this.shownZones();
    // The colour follows the search count: the zone with the most searches is the strongest.
    const mostSearches = Math.max(1, ...zones.map((highlighted) => highlighted.searchCount));
    const zoneMode = this.model().mode === 'zone';
    return zones.map((highlighted) => {
      const { south, west, north, east } = highlighted.zone;
      const mapZone: MapZone = {
        south,
        west,
        north,
        east,
        intensity: highlighted.searchCount / mostSearches,
      };
      // In area mode a zone has no id, so a click on it is a click on the map.
      if (zoneMode) {
        mapZone.id = zoneId(highlighted.zone);
      }
      return mapZone;
    });
  });

  protected readonly circle = computed<MapCircle | null>(() => {
    const center = this.areaCenter();
    return center === null
      ? null
      : { center, radiusMeters: Number(this.model().radius) * 1000 };
  });

  protected readonly area = httpResource<DemandSummaryDto>(() => {
    const period = this.period();
    const center = this.areaCenter();
    if (period === null || center === null) {
      return undefined;
    }
    const radius = this.model().radius;
    return `/api/exploration/demand/area?latitude=${center.latitude}&longitude=${center.longitude}&radiusKilometers=${radius}&${period}`;
  });

  protected readonly areaError = computed(() =>
    this.area.error()
      ? serverMessage(this.area.error(), 'Could not load the area analytics.')
      : null,
  );

  protected readonly zoneDetails = httpResource<ZoneDemandDto>(() => {
    const period = this.period();
    const zone = this.selectedZone();
    if (period === null || zone === null) {
      return undefined;
    }
    return `/api/exploration/demand/zones/${zone.row}/${zone.column}?${period}`;
  });

  protected readonly zoneDetailsError = computed(() =>
    this.zoneDetails.error()
      ? serverMessage(this.zoneDetails.error(), 'Could not load the zone details.')
      : null,
  );

  constructor() {
    // After a failed read the resource has no value, but the map must keep its zones; so each
    // successful answer is kept in a signal of its own.
    effect(() => {
      if (this.zones.hasValue()) {
        this.shownZones.set(this.zones.value());
      }
    });
  }

  protected onBoundsChanged(bounds: MapBounds): void {
    this.bounds.set(bounds);
  }

  protected onZoneSelected(id: string): void {
    const highlighted = this.shownZones().find((zone) => zoneId(zone.zone) === id);
    if (highlighted !== undefined) {
      this.selectedZone.set(highlighted.zone);
    }
  }
}

function zoneId(zone: DemandZoneDto): string {
  return `${zone.row}/${zone.column}`;
}
