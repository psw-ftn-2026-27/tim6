import { httpResource } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import { ClubDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { ClubCard } from '../club-card/club-card';

@Component({
  imports: [ClubCard, SocialMenu],
  selector: 'app-club-list',
  styleUrl: './club-list.scss',
  templateUrl: './club-list.html',
})
export class ClubList {
  protected readonly auth = inject(Auth);

  protected readonly clubs = httpResource<PageResult<ClubDto>>(
    () => '/api/social/clubs?page=1&pageSize=20',
  );
}
