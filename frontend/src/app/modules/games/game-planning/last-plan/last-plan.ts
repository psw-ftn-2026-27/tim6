import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EndedPlanDto } from '../../api/games-api-types';
import { PlanOutcome } from '../plan-outcome/plan-outcome';

// How the explorer's last plan ended, with the way to all their plans.
@Component({
  imports: [PlanOutcome, RouterLink],
  selector: 'app-last-plan',
  templateUrl: './last-plan.html',
})
export class LastPlan {
  readonly plan = input.required<EndedPlanDto>();
}
