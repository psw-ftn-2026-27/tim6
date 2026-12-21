import { httpResource } from '@angular/common/http';
import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  GeographicMap,
  MapCircle,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { QuestionnaireResultsDto } from '../../api/exploration-api-types';

// The radius of the most-requested area, as the server counts it.
const AREA_RADIUS_METERS = 2000;

@Component({
  imports: [GeographicMap, RouterLink],
  selector: 'app-questionnaire-results',
  styleUrl: './questionnaire-results.scss',
  templateUrl: './questionnaire-results.html',
})
export class QuestionnaireResults {
  // The tour survey id from the route /exploration/questionnaires/:id.
  readonly id = input.required<string>();

  // The author's own survey with its results; the server answers 404 for a missing or foreign one.
  protected readonly results = httpResource<QuestionnaireResultsDto>(
    () => `/api/exploration/questionnaires/${this.id()}/results`,
  );

  protected readonly loadError = computed(() =>
    this.results.error()
      ? serverMessage(this.results.error(), 'The tour survey was not found.')
      : null,
  );

  // One pin for the location of every answer.
  protected readonly pins = computed<MapPin[]>(() =>
    this.results.hasValue() ? this.results.value().answers.map((answer) => answer.location) : [],
  );

  // The most-requested area as a 2 km circle around its center, or null when there is none.
  protected readonly circle = computed<MapCircle | null>(() => {
    const area = this.results.hasValue() ? this.results.value().mostRequestedArea : null;
    return area === null ? null : { center: area.center, radiusMeters: AREA_RADIUS_METERS };
  });

  protected formatTime(value: string): string {
    return new Date(value).toLocaleString('en-GB');
  }
}
