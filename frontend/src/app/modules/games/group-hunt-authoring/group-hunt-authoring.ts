import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import {
  GroupHuntDetailsDto,
  MoveStationDto,
  StationContentDto,
  StationMoveDirection,
} from '../api/games-api-types';

const BASE_URL = '/api/games/group-hunts';

// The commands of the group hunt pages. On the server they belong to three groups: the hunt as
// a whole, its stations and its status.
@Injectable({ providedIn: 'root' })
export class GroupHuntAuthoring {
  private readonly http = inject(HttpClient);

  // Returns the id of the new draft.
  async create(dto: GroupHuntDetailsDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(BASE_URL, dto));
  }

  async editDetails(id: string, dto: GroupHuntDetailsDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}`, dto));
  }

  async delete(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}`));
  }

  // The new station is added after the last one. Returns its id.
  async addStation(id: string, dto: StationContentDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(`${BASE_URL}/${id}/stations`, dto));
  }

  async editStation(id: string, stationId: string, dto: StationContentDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}/stations/${stationId}`, dto));
  }

  async removeStation(id: string, stationId: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}/stations/${stationId}`));
  }

  // Swaps the station's number with the station above or below it.
  async moveStation(id: string, stationId: string, direction: StationMoveDirection): Promise<void> {
    const dto: MoveStationDto = { direction };
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/stations/${stationId}/move`, dto));
  }

  // Publishes a draft or republishes a retired hunt; the server checks that it is complete.
  async publish(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/publish`, null));
  }

  async retire(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/retire`, null));
  }

  async archive(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/archive`, null));
  }
}
