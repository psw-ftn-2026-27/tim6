import { Routes } from '@angular/router';
import { MyAudiences } from './audience-membership/my-audiences/my-audiences';
import { MyAudience } from './audience-analytics/my-audience/my-audience';
import { CreateBlog } from './blog-authoring/create-blog/create-blog';
import { MyBlogs } from './blog-authoring/my-blogs/my-blogs';
import { BlogDetail } from './blog-reading/blog-detail/blog-detail';
import { BlogList } from './blog-reading/blog-list/blog-list';
import { CompanionRecommendations } from './following/companion-recommendations/companion-recommendations';
import { FindPeople } from './following/find-people/find-people';
import { FollowRequests } from './following/follow-requests/follow-requests';
import { FollowedUsers } from './following/followed-users/followed-users';
import { Followers } from './following/followers/followers';
import { UserProfile } from './following/user-profile/user-profile';
import { CreateClub } from './club-authoring/create-club/create-club';
import { MyClubs } from './club-authoring/my-clubs/my-clubs';
import { ClubDetail } from './club-reading/club-detail/club-detail';
import { ClubList } from './club-reading/club-list/club-list';
import { ClubJoinRequests } from './club-moderation/club-join-requests/club-join-requests';
import { ClubMembers } from './club-moderation/club-members/club-members';
import { ConversationList } from './direct-conversation-messaging/conversation-list/conversation-list';
import { DirectConversation } from './direct-conversation-messaging/direct-conversation/direct-conversation';
import { SentInvitations } from './club-invitations/sent-invitations/sent-invitations';
import { MyInvitations } from './club-reading/my-invitations/my-invitations';
import { roleGuard } from '../../core/auth/role-guard';
import { CreateExperience } from './experience-authoring/create-experience/create-experience';
import { MyExperiences } from './experience-authoring/my-experiences/my-experiences';
import { ExperienceDetail } from './experience-reading/experience-detail/experience-detail';
import { CreateStory } from './story-authoring/create-story/create-story';
import { MyStories } from './story-authoring/my-stories/my-stories';
import { StoryInsights } from './story-authoring/story-insights/story-insights';
import { UserHighlights } from './story-viewing/user-highlights/user-highlights';
import { UserStories } from './story-viewing/user-stories/user-stories';
import { CollectionStories } from './travel-collection-authoring/collection-stories/collection-stories';
import { MyCollections } from './travel-collection-authoring/my-collections/my-collections';
import { PublishCollection } from './travel-collection-authoring/publish-collection/publish-collection';
import { CollectionList } from './travel-collection-reading/collection-list/collection-list';
import { PublicCollectionStories } from './travel-collection-reading/public-collection-stories/public-collection-stories';
import { CreateTrip } from './trip-authoring/create-trip/create-trip';
import { MyTrips } from './trip-authoring/my-trips/my-trips';
import { TripDetail } from './trip-reading/trip-detail/trip-detail';
import { TripSchedule } from './trip-scheduling/trip-schedule/trip-schedule';

export const socialRoutes: Routes = [
  // The same page as following; it shows the published blogs to a guest.
  { path: '', component: FollowedUsers },
  { path: 'blogs', component: BlogList },
  { path: 'mine', component: MyBlogs, canActivate: [roleGuard('explorer')] },
  { path: 'create', component: CreateBlog, canActivate: [roleGuard('explorer')] },
  { path: 'requests', component: FollowRequests },
  { path: 'following', component: FollowedUsers },
  { path: 'followers', component: Followers },
  { path: 'people', component: FindPeople },
  // Linked from other modules (Games' group hunt); renaming it is a cross-team change.
  { path: 'people/:userId', component: UserProfile },
  { path: 'companions', component: CompanionRecommendations },
  { path: 'clubs', component: ClubList },
  { path: 'clubs/mine', component: MyClubs },
  { path: 'clubs/create', component: CreateClub },
  { path: 'clubs/invitations', component: MyInvitations },
  { path: 'clubs/:id/requests', component: ClubJoinRequests },
  { path: 'clubs/:id/members', component: ClubMembers },
  { path: 'clubs/:id/invitations', component: SentInvitations },
  { path: 'clubs/:id', component: ClubDetail },
  // mine and create stay above :id, because the router picks the first path that matches.
  // Only experiences/:id is meant to be open to a guest.
  { path: 'experiences/mine', component: MyExperiences },
  { path: 'experiences/create', component: CreateExperience },
  { path: 'experiences/:id', component: ExperienceDetail },
  { path: 'stories/mine', component: MyStories },
  { path: 'stories/mine/:storyId/insights', component: StoryInsights },
  { path: 'stories/create', component: CreateStory },
  { path: 'stories/users/:userId', component: UserStories },
  { path: 'stories/users/:userId/highlights', component: UserHighlights },
  { path: 'collections', component: CollectionList, canActivate: [roleGuard('explorer')] },
  // mine and its children stay above :collectionId, because the router picks the first path that matches.
  { path: 'collections/mine', component: MyCollections },
  { path: 'collections/mine/tours/:tourId', component: CollectionStories },
  { path: 'collections/mine/tours/:tourId/publish', component: PublishCollection },
  {
    path: 'collections/:collectionId',
    component: PublicCollectionStories,
    canActivate: [roleGuard('explorer')],
  },
  { path: 'trips', component: MyTrips, canActivate: [roleGuard('explorer')] },
  // create stays above :id, because the router picks the first path that matches.
  { path: 'trips/create', component: CreateTrip, canActivate: [roleGuard('explorer')] },
  { path: 'trips/:id', component: TripDetail, canActivate: [roleGuard('explorer')] },
  { path: 'trips/:id/schedule', component: TripSchedule, canActivate: [roleGuard('explorer')] },
  { path: 'messages', component: ConversationList },
  { path: 'messages/:conversationId', component: DirectConversation },
  // Linked from other modules (Exploration's tour completion screen); renaming it is a cross-team change.
  { path: 'audiences', component: MyAudiences, canActivate: [roleGuard('explorer')] },
  { path: 'my-audience', component: MyAudience, canActivate: [roleGuard('explorer')] },
  { path: ':id', component: BlogDetail },
];
