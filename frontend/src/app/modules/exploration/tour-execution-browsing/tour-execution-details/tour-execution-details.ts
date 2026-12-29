import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { GeographicMap, MapCoordinate } from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { TourExecutionDetailsDto } from '../../api/exploration-api-types';

@Component({
  imports: [GeographicMap, RouterLink],
  selector: 'app-tour-execution-details',
  styleUrl: './tour-execution-details.scss',
  templateUrl: './tour-execution-details.html',
})
export class TourExecutionDetails {
  // The execution id from the route /exploration/executions/:executionId.
  readonly executionId = input.required<string>();

  protected readonly execution = httpResource<TourExecutionDetailsDto>(
    () => `/api/exploration/tour-executions/${this.executionId()}`,
  );
  protected readonly loadError = computed(() => {
    const error = this.execution.error();
    if (!error) {
      return null;
    }
    // The server answers 404 both for a missing execution and for someone else's.
    return error instanceof HttpErrorResponse && error.status === 404
      ? 'Execution not found'
      : serverMessage(error, 'The execution could not be loaded.');
  });

  // The key points in tour order: the pins, and the points of the planned route.
  protected readonly keyPointLocations = computed<MapCoordinate[]>(() =>
    this.execution.hasValue()
      ? this.execution.value().keyPoints.map((keyPoint) => keyPoint.location)
      : [],
  );
  protected readonly routeFailed = signal(false);

  // One segment for each time the tour was started or resumed. The map draws a single line, so
  // it shows one segment at a time, and the gap between two of them never looks travelled.
  protected readonly segments = computed(() =>
    this.execution.hasValue() ? this.execution.value().pathSegments : [],
  );
  // Until the explorer picks a segment, the last one is shown.
  protected readonly pickedSegment = signal<number | null>(null);
  protected readonly shownSegment = computed(
    () => this.pickedSegment() ?? this.segments().length - 1,
  );
  protected readonly path = computed<MapCoordinate[]>(
    () => this.segments()[this.shownSegment()] ?? [],
  );

  protected formatDate(value: string): string {
    return new Date(value).toLocaleDateString('en-GB');
  }

  protected formatTime(value: string): string {
    return new Date(value).toLocaleString('en-GB');
  }
}
