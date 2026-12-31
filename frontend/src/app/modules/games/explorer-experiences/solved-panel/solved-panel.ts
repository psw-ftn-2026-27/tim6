import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { XpAwardDto } from '../../api/games-api-types';
import { CoinIcon } from '../../coins/coin-icon/coin-icon';
import { LevelBadge } from '../level-badge/level-badge';

// The result of a solved challenge, the same on the quiz, social and location screens: the XP
// the result added, the total XP and level after it, a "Level up!" part when the level rose, an
// optional message from the challenge, and "Back to Games". A result from before levels has no
// award (null); it then shows the earned XP alone. An award from before coins has 0 coins and
// shows no line for them.
@Component({
  imports: [CoinIcon, LevelBadge, RouterLink],
  selector: 'app-solved-panel',
  styleUrl: './solved-panel.scss',
  templateUrl: './solved-panel.html',
})
export class SolvedPanel {
  readonly award = input.required<XpAwardDto | null>();
  readonly earnedXp = input.required<number>();
  readonly message = input<string | null>(null);
}
