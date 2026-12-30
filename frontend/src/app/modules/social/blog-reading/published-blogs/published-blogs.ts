import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BlogDto } from '../../api/social-api-types';
import { BlogCard } from '../blog-card/blog-card';

// The published blogs, shown on the "All blogs" page and on /social to a guest.
@Component({
  imports: [BlogCard, RouterLink],
  selector: 'app-published-blogs',
  styleUrl: './published-blogs.scss',
  templateUrl: './published-blogs.html',
})
export class PublishedBlogs {
  readonly blogs = input.required<BlogDto[]>();
  readonly loading = input(false);
  readonly failed = input(false);
  readonly showCreate = input(false);
}
