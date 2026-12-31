import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { InviteTeamDto, RenameTeamDto } from '../api/games-api-types';

const BASE_URL = '/api/games/teams';

// The commands of the team page, also those of its invitation.
@Injectable({ providedIn: 'root' })
export class TeamManaging {
  private readonly http = inject(HttpClient);

  async rename(teamId: string, rename: RenameTeamDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${teamId}/name`, rename));
  }

  async leave(teamId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${teamId}/leave`, null));
  }

  async invite(teamId: string, invite: InviteTeamDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${teamId}/invitation`, invite));
  }

  async acceptInvitation(invitationId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/invitations/${invitationId}/accept`, null));
  }

  async declineInvitation(invitationId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/invitations/${invitationId}/decline`, null));
  }
}
