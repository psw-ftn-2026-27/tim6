import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormedGroupDto } from '../../api/games-api-types';

// The group formed in the waiting room, with the email of every member and the way to its run.
@Component({
  imports: [RouterLink],
  selector: 'app-formed-group',
  styleUrl: './formed-group.scss',
  templateUrl: './formed-group.html',
})
export class FormedGroup {
  readonly group = input.required<FormedGroupDto>();
}
