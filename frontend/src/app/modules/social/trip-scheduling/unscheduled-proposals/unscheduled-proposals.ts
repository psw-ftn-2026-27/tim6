import { Component, input, output } from '@angular/core';
import { ScheduleActivityDto, UnscheduledProposalDto } from '../../api/social-api-types';
import { ScheduleForm } from '../schedule-form/schedule-form';

@Component({
  imports: [ScheduleForm],
  selector: 'app-unscheduled-proposals',
  styleUrl: './unscheduled-proposals.scss',
  templateUrl: './unscheduled-proposals.html',
})
export class UnscheduledProposals {
  // Shown in the order the server returns them: most votes first.
  readonly proposals = input.required<UnscheduledProposalDto[]>();
  readonly startDate = input.required<string>();
  readonly endDate = input.required<string>();
  // False once the trip has ended: the proposals are shown without the buttons.
  readonly canEdit = input.required<boolean>();
  // The proposal whose form is open, on the whole page at most one.
  readonly openProposalId = input<string | null>(null);
  readonly pending = input(false);
  readonly formError = input<string | null>(null);

  readonly openForm = output<string>();
  readonly schedule = output<ScheduleActivityDto>();
  readonly cancelForm = output<void>();
}
