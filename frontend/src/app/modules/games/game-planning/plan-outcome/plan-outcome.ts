import { Component, input } from '@angular/core';
import { EndedPlanDto } from '../../api/games-api-types';

// How one plan ended: the outcome, how many challenges were solved out of all, and the bonus XP
// when the plan succeeded.
@Component({
  selector: 'app-plan-outcome',
  styleUrl: './plan-outcome.scss',
  templateUrl: './plan-outcome.html',
})
export class PlanOutcome {
  readonly plan = input.required<EndedPlanDto>();
}
