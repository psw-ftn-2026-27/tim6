import { DatePipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { AudienceMemberDto } from '../../api/social-api-types';

@Component({
  imports: [DatePipe],
  selector: 'app-member-details',
  styleUrl: './member-details.scss',
  templateUrl: './member-details.html',
})
export class MemberDetails {
  readonly member = input.required<AudienceMemberDto>();
  readonly closed = output<void>();
}
