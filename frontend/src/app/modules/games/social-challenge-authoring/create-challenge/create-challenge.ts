import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, max, maxLength, min, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { GeographicMap, MapCoordinate } from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { LocationDto } from '../../api/games-api-types';
import { SocialChallengeAuthoring } from '../social-challenge-authoring';

@Component({
  imports: [FormField, GeographicMap, RouterLink],
  selector: 'app-create-challenge',
  styleUrl: './create-challenge.scss',
  templateUrl: './create-challenge.html',
})
export class CreateChallenge {
  private readonly socialChallengeAuthoring = inject(SocialChallengeAuthoring);
  private readonly router = inject(Router);
  private readonly auth = inject(Auth);

  protected readonly isAdministrator = computed(
    () => this.auth.user()?.roles.includes('administrator') ?? false,
  );

  // The time-window rules (start and end differ, 1 to 6 hours, may cross midnight) are
  // checked by the server; its message is shown above the form.
  protected readonly form = form(
    signal({
      name: '',
      start: '',
      end: '',
      requiredPeople: 2,
      rangeInMeters: 20,
      xp: 1,
      exitMessage: '',
    }),
    (path) => {
      required(path.name, { message: 'Name is required.' });
      maxLength(path.name, 200, { message: 'Name can have at most 200 characters.' });
      required(path.start, { message: 'Start is required.' });
      required(path.end, { message: 'End is required.' });
      required(path.requiredPeople, { message: 'Number of people is required.' });
      min(path.requiredPeople, 2, { message: 'At least 2 people are required.' });
      max(path.requiredPeople, 30, { message: 'At most 30 people are allowed.' });
      required(path.rangeInMeters, { message: 'Range is required.' });
      min(path.rangeInMeters, 20, { message: 'Range is at least 20 m.' });
      max(path.rangeInMeters, 300, { message: 'Range is at most 300 m.' });
      required(path.xp, { message: 'XP is required.' });
      min(path.xp, 1, { message: 'XP must be between 1 and 100.' });
      max(path.xp, 100, { message: 'XP must be between 1 and 100.' });
      required(path.exitMessage, { message: 'Exit message is required.' });
    },
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // A map click is not typed text, so the chosen location is kept next to the form.
  protected readonly location = signal<LocationDto | null>(null);

  protected onLocationSelected(coordinate: MapCoordinate): void {
    this.location.set({ latitude: coordinate.latitude, longitude: coordinate.longitude });
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.socialChallengeAuthoring.create({
        name: this.form.name().value(),
        timeWindow: { start: this.form.start().value(), end: this.form.end().value() },
        requiredPeople: this.form.requiredPeople().value(),
        rangeInMeters: this.form.rangeInMeters().value(),
        xp: this.form.xp().value(),
        exitMessage: this.form.exitMessage().value(),
        location: this.location(),
      });
      await this.router.navigate(['/games/challenges']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The challenge was not saved.'));
    } finally {
      this.pending.set(false);
    }
  }
}
