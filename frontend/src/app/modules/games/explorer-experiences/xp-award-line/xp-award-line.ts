import { Component, input } from '@angular/core';
import { XpAwardDto } from '../../api/games-api-types';
import { CoinIcon } from '../../coins/coin-icon/coin-icon';
import { LevelBadge } from '../level-badge/level-badge';

// The XP a result added, the total XP and level right after it, and a "Level up!" message when
// it raised the level. A result from before levels has no award (null), and a result that added
// no XP shows nothing either. The coins have their own line, left out when the award has none.
@Component({
  imports: [CoinIcon, LevelBadge],
  selector: 'app-xp-award-line',
  styleUrl: './xp-award-line.scss',
  templateUrl: './xp-award-line.html',
})
export class XpAwardLine {
  readonly award = input.required<XpAwardDto | null>();
}
