import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { User } from '../../../../core/auth/auth';

export type SocialTopic =
  | 'people'
  | 'messages'
  | 'clubs'
  | 'trips'
  | 'collections'
  | 'blogs'
  | 'audience';

export type SocialPage =
  | 'following'
  | 'followers'
  | 'follow-requests'
  | 'find-people'
  | 'companions'
  | 'all-clubs'
  | 'my-clubs'
  | 'club-invitations'
  | 'all-collections'
  | 'my-collections'
  | 'all-blogs'
  | 'my-blogs'
  | 'my-experiences'
  | 'my-audience'
  | 'followed-authors';

// Who sees a link: everyone (guests too), every signed-in user, or only an explorer.
type Access = 'everyone' | 'signed-in' | 'explorer';

interface MenuPage {
  id: SocialPage;
  label: string;
  link: string;
  access: Access;
}

// A topic opens its own link; a topic without pages has no second row.
interface MenuTopic {
  id: SocialTopic;
  label: string;
  link: string;
  access: Access;
  pages: MenuPage[];
}

const topics: MenuTopic[] = [
  {
    id: 'people',
    label: 'People',
    link: '/social/following',
    access: 'signed-in',
    pages: [
      { id: 'following', label: 'Following', link: '/social/following', access: 'signed-in' },
      { id: 'followers', label: 'Followers', link: '/social/followers', access: 'signed-in' },
      { id: 'follow-requests', label: 'Requests', link: '/social/requests', access: 'signed-in' },
      { id: 'find-people', label: 'Find people', link: '/social/people', access: 'signed-in' },
      { id: 'companions', label: 'Companions', link: '/social/companions', access: 'signed-in' },
    ],
  },
  { id: 'messages', label: 'Messages', link: '/social/messages', access: 'signed-in', pages: [] },
  {
    id: 'clubs',
    label: 'Clubs',
    link: '/social/clubs',
    access: 'signed-in',
    pages: [
      { id: 'all-clubs', label: 'All clubs', link: '/social/clubs', access: 'signed-in' },
      { id: 'my-clubs', label: 'My clubs', link: '/social/clubs/mine', access: 'signed-in' },
      {
        id: 'club-invitations',
        label: 'Invitations',
        link: '/social/clubs/invitations',
        access: 'signed-in',
      },
    ],
  },
  { id: 'trips', label: 'Trips', link: '/social/trips', access: 'explorer', pages: [] },
  {
    id: 'collections',
    label: 'Collections',
    link: '/social/collections',
    access: 'explorer',
    pages: [
      {
        id: 'all-collections',
        label: 'All collections',
        link: '/social/collections',
        access: 'explorer',
      },
      {
        id: 'my-collections',
        label: 'My collections',
        link: '/social/collections/mine',
        access: 'explorer',
      },
    ],
  },
  {
    id: 'blogs',
    label: 'Blogs',
    link: '/social/blogs',
    access: 'everyone',
    pages: [
      { id: 'all-blogs', label: 'All blogs', link: '/social/blogs', access: 'everyone' },
      { id: 'my-blogs', label: 'My blogs', link: '/social/mine', access: 'explorer' },
      {
        id: 'my-experiences',
        label: 'My experiences',
        link: '/social/experiences/mine',
        access: 'explorer',
      },
    ],
  },
  {
    id: 'audience',
    label: 'Audience',
    link: '/social/my-audience',
    access: 'explorer',
    pages: [
      { id: 'my-audience', label: 'My audience', link: '/social/my-audience', access: 'explorer' },
      {
        id: 'followed-authors',
        label: 'Authors I follow',
        link: '/social/audiences',
        access: 'explorer',
      },
    ],
  },
];

function canSee(access: Access, user: User | null): boolean {
  if (access === 'everyone') {
    return true;
  }
  if (access === 'signed-in') {
    return user !== null;
  }
  return user?.roles.includes('explorer') ?? false;
}

// The two rows on top of the social pages: the topics, and the pages of the current topic.
// It only hides links; the routes and the server decide who may open a page.
@Component({
  imports: [RouterLink],
  selector: 'app-social-menu',
  styleUrl: './social-menu.scss',
  templateUrl: './social-menu.html',
})
export class SocialMenu {
  readonly topic = input.required<SocialTopic>();
  // Left out on a page that belongs to a topic but to none of the pages in its second row.
  readonly page = input<SocialPage | null>(null);
  readonly user = input.required<User | null>();

  protected readonly visibleTopics = computed(() =>
    topics.filter((topic) => canSee(topic.access, this.user())),
  );
  protected readonly visiblePages = computed(() => {
    const current = this.visibleTopics().find((topic) => topic.id === this.topic());
    return (current?.pages ?? []).filter((page) => canSee(page.access, this.user()));
  });
}
