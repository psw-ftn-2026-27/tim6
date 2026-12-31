import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ExplorerLevelDto } from '../../api/games-api-types';
import { CoinIcon } from '../../coins/coin-icon/coin-icon';
import { LevelBadge } from '../level-badge/level-badge';

// The explorer's level, total XP and progress toward the next level. The server computes the
// level and its thresholds; at the highest level there is no next one and the bar is full.
// The balance of Game coins stands on the same card.
@Component({
  imports: [CoinIcon, LevelBadge, RouterLink],
  selector: 'app-level-summary',
  styleUrl: './level-summary.scss',
  templateUrl: './level-summary.html',
})
export class LevelSummary {
  readonly level = input.required<ExplorerLevelDto>();
  // Null while the balance is loading or could not be read; the card then does not show it.
  readonly coinBalance = input.required<number | null>();

  protected readonly progressPercent = computed(() => {
    const level = this.level();
    if (level.nextLevelThreshold === null) {
      return 100;
    }
    const earned = level.totalXp - level.levelThreshold;
    const needed = level.nextLevelThreshold - level.levelThreshold;
    return Math.round((earned / needed) * 100);
  });

  protected readonly xpToNextLevel = computed(() => {
    const level = this.level();
    return level.nextLevelThreshold === null ? null : level.nextLevelThreshold - level.totalXp;
  });
}
