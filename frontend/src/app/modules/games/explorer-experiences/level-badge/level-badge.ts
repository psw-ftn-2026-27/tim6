import { Component, computed, input } from '@angular/core';

// The emoji of each level's title, Level 1 first.
const levelEmojis = ['🌱', '🥾', '🧭', '🔭', '🗺️', '⛵', '🏔️', '🔥', '🚀', '👑'];

// A circle in the colour of the level's rank with the emoji of its title. Until the platform
// adds rank colours to the tokens, the ranks use existing colour tokens.
@Component({
  selector: 'app-level-badge',
  styleUrl: './level-badge.scss',
  templateUrl: './level-badge.html',
})
export class LevelBadge {
  readonly level = input.required<number>();
  // A larger circle, for the level-up part of a result.
  readonly large = input(false);

  protected readonly emoji = computed(() => levelEmojis[this.level() - 1] ?? levelEmojis[0]);

  protected readonly color = computed(() => {
    const level = this.level();
    if (level >= 10) {
      return 'var(--color-warning)';
    }
    if (level === 9) {
      return 'var(--color-games)';
    }
    if (level >= 7) {
      return 'var(--color-position)';
    }
    if (level >= 5) {
      return 'var(--color-accent)';
    }
    if (level >= 3) {
      return 'var(--color-success)';
    }
    return 'var(--color-border-strong)';
  });
}
