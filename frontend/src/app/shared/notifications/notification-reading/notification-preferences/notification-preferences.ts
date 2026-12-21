import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { NotificationPreferenceDto } from '../../../api/notification-api-types';
import { serverMessage } from '../../../util/server-message';
import { NotificationReading } from '../notification-reading';

@Component({
  imports: [RouterLink],
  selector: 'app-notification-preferences',
  templateUrl: './notification-preferences.html',
  styleUrl: './notification-preferences.scss',
})
export class NotificationPreferences {
  private readonly reading = inject(NotificationReading);

  protected readonly preferences = httpResource<NotificationPreferenceDto[]>(
    () => '/api/shared/notifications/preferences',
  );
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async setTypeEnabled(preference: NotificationPreferenceDto): Promise<void> {
    await this.run(() => this.reading.setTypeEnabled(preference.type, !preference.enabled));
  }

  protected async disableAll(): Promise<void> {
    await this.run(() => this.reading.disableAll());
  }

  private async run(command: () => Promise<void>): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await command();
      this.preferences.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not save notification preferences.'));
    } finally {
      this.pending.set(false);
    }
  }
}
