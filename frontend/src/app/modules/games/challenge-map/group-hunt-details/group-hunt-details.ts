import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ChallengeOnMapDto, GroupHuntOnMapSectionDto } from '../../api/games-api-types';

// The group hunt selected on the map, shown below it. For a group hunt, canActivate means the
// explorer has not solved it and is within 100 m of the meeting point; it only enables the button,
// the server checks the rules on joining. The page joins and shows a refusal here.
@Component({
  imports: [RouterLink],
  selector: 'app-group-hunt-details',
  styleUrl: './group-hunt-details.scss',
  templateUrl: './group-hunt-details.html',
})
export class GroupHuntDetails {
  readonly challenge = input.required<ChallengeOnMapDto>();
  readonly groupHunt = input.required<GroupHuntOnMapSectionDto>();
  readonly joining = input(false);
  readonly joinError = input<string | null>(null);

  // The id of the group hunt whose waiting room to join.
  readonly join = output<string>();
}
