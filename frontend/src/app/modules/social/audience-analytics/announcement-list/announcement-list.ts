import { DatePipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { MyAnnouncementDto } from '../../api/social-api-types';

@Component({
  imports: [DatePipe],
  selector: 'app-announcement-list',
  styleUrl: './announcement-list.scss',
  templateUrl: './announcement-list.html',
})
export class AnnouncementList {
  readonly announcements = input.required<MyAnnouncementDto[]>();
}
