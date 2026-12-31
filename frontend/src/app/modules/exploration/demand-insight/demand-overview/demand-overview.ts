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
  ZoneCoverageDto,
  ZoneDemandDto,
} from '../../api/exploration-api-types';
import { DemandSummary } from '../demand-summary/demand-summary';

// What a click on the map does: choose the center of an area, or open a highlighted or covered
// zone.
type ClickMode = 'area' | 'zone';

// The author's demand insight: highlighted and covered zones on the map for the chosen period,
// the analytics of a chosen area, and the details and coverage of a chosen zone, all on this page.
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

  // The highlighted zone the author clicked in zone mode, for "Zone details". It stays chosen
  // when the period changes.
  protected readonly selectedZone = signal<DemandZoneDto | null>(null);

  // The covered zone the author clicked in zone mode, for "Zone coverage". It stays chosen when
  // the period changes.
  protected readonly coveredZone = signal<DemandZoneDto | null>(null);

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

  // Covered zones are read for the same period and visible part as the highlighted ones.
  protected readonly coveredZones = httpResource<DemandZoneDto[]>(() => {
    const period = this.period();
    const bounds = this.bounds();
    if (period === null || bounds === null) {
      return undefined;
    }
    const { south, west, north, east } = bounds;
    return `/api/exploration/demand/zones/covered?${period}&south=${south}&west=${west}&north=${north}&east=${east}`;
  });

  // The server answers 400 for a period that starts after it ends; the message is shown next
  // to the period.
  protected readonly periodError = computed(() => {
    if (this.zones.error()) {
      return serverMessage(this.zones.error(), 'Could not load the highlighted zones.');
    }
    if (this.coveredZones.error()) {
      return serverMessage(this.coveredZones.error(), 'Could not load the covered zones.');
    }
    return null;
  });

  // The zones on the map. A failed read leaves the previous zones as they were.
  private readonly shownZones = signal<HighlightedZoneDto[]>([]);
  private readonly shownCoveredZones = signal<DemandZoneDto[]>([]);

  // One map zone per zone: a highlighted zone is filled, a covered zone is outlined, and a zone
  // that is both has fill and outline.
  protected readonly mapZones = computed<MapZone[]>(() => {
    const highlightedZones = this.period() === null ? [] : this.shownZones();
    const coveredZones = this.period() === null ? [] : this.shownCoveredZones();
    // The colour follows the search count: the zone with the most searches is the strongest.
    const mostSearches = Math.max(
      1,
      ...highlightedZones.map((highlighted) => highlighted.searchCount),
    );
    const zoneMode = this.model().mode === 'zone';

    // The map zones by zone id, so a covered zone finds its highlighted zone.
    const mapZones = new Map<string, MapZone>();
    for (const highlighted of highlightedZones) {
      const { south, west, north, east } = highlighted.zone;
      mapZones.set(zoneId(highlighted.zone), {
        south,
        west,
        north,
        east,
        intensity: highlighted.searchCount / mostSearches,
        appearance: 'fill',
      });
    }
    for (const covered of coveredZones) {
      const mapZone = mapZones.get(zoneId(covered));
      if (mapZone !== undefined) {
        mapZone.appearance = 'both';
      } else {
        const { south, west, north, east } = covered;
        // An outlined zone has no fill, so its intensity is not seen.
        mapZones.set(zoneId(covered), {
          south,
          west,
          north,
          east,
          intensity: 0,
          appearance: 'outline',
        });
      }
    }

    // In area mode a zone has no id, so a click on it is a click on the map.
    if (zoneMode) {
      for (const [id, mapZone] of mapZones) {
        mapZone.id = id;
      }
    }
    return [...mapZones.values()];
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

  // A zone that is not covered in the period is rejected by the server; the message is shown in
  // the "Zone coverage" section.
  protected readonly coverage = httpResource<ZoneCoverageDto>(() => {
    const period = this.period();
    const zone = this.coveredZone();
    if (period === null || zone === null) {
      return undefined;
    }
    return `/api/exploration/demand/zones/${zone.row}/${zone.column}/coverage?${period}`;
  });

  protected readonly coverageError = computed(() =>
    this.coverage.error()
      ? serverMessage(this.coverage.error(), 'Could not load the zone coverage.')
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
    effect(() => {
      if (this.coveredZones.hasValue()) {
        this.shownCoveredZones.set(this.coveredZones.value());
      }
    });
  }

  protected onBoundsChanged(bounds: MapBounds): void {
    this.bounds.set(bounds);
  }

  // A click shows only the sections that match the zone: "Zone details" for a highlighted zone,
  // "Zone coverage" for a covered zone, and both for a zone that is both.
  protected onZoneSelected(id: string): void {
    const highlighted = this.shownZones().find((zone) => zoneId(zone.zone) === id);
    const covered = this.shownCoveredZones().find((zone) => zoneId(zone) === id);
    this.selectedZone.set(highlighted?.zone ?? null);
    this.coveredZone.set(covered ?? null);
  }

  protected formatDate(value: string): string {
    return new Date(value).toLocaleDateString('en-GB');
  }
}

function zoneId(zone: DemandZoneDto): string {
  return `${zone.row}/${zone.column}`;
}
