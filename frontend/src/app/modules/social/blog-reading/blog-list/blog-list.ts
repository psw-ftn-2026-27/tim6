import { httpResource } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import { BlogDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { PublishedBlogs } from '../published-blogs/published-blogs';

@Component({
  imports: [PublishedBlogs, SocialMenu],
  selector: 'app-blog-list',
  styleUrl: './blog-list.scss',
  templateUrl: './blog-list.html',
})
export class BlogList {
  protected readonly auth = inject(Auth);

  protected readonly blogs = httpResource<PageResult<BlogDto>>(
    () => '/api/social/blogs/published?page=1&pageSize=20',
  );
}
