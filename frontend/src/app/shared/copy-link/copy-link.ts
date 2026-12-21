import { Component, DOCUMENT, DestroyRef, inject, signal } from '@angular/core';

type CopyOutcome = 'copied' | 'failed';

const OUTCOME_VISIBLE_MILLISECONDS = 2000;

// Copies the full address of the current page and briefly says whether it worked. It reads
// the address and writes the clipboard itself, both outside the subset, so a page only
// places it and passes nothing.
@Component({
  selector: 'app-copy-link',
  styleUrl: './copy-link.scss',
  templateUrl: './copy-link.html',
})
export class CopyLink {
  private readonly document = inject(DOCUMENT);

  protected readonly outcome = signal<CopyOutcome | null>(null);

  private outcomeTimeout: ReturnType<typeof setTimeout> | null = null;

  constructor() {
    inject(DestroyRef).onDestroy(() => this.clearOutcomeTimeout());
  }

  protected async copy(): Promise<void> {
    try {
      await navigator.clipboard.writeText(this.document.location.href);
      this.show('copied');
    } catch {
      this.show('failed');
    }
  }

  private show(outcome: CopyOutcome): void {
    this.clearOutcomeTimeout();
    this.outcome.set(outcome);
    this.outcomeTimeout = setTimeout(() => this.outcome.set(null), OUTCOME_VISIBLE_MILLISECONDS);
  }

  private clearOutcomeTimeout(): void {
    if (this.outcomeTimeout !== null) {
      clearTimeout(this.outcomeTimeout);
      this.outcomeTimeout = null;
    }
  }
}
