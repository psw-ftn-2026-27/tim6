export type BlogStatus = 'Draft' | 'Published' | 'Closed';

export interface CommentDto {
  id: string;
  userId: string;
  userEmail: string | null;
  text: string;
  createdAt: string;
  lastModifiedAt: string;
  editableUntil: string;
}

export interface BlogDto {
  id: string;
  authorId: string;
  authorEmail: string | null;
  title: string;
  description: string;
  createdAt: string;
  lastModifiedAt: string;
  images: string[];
  status: BlogStatus;
  comments: CommentDto[];
  score: number;
}

export interface CreateBlogDto {
  title: string;
  description: string;
  images: string[] | null;
}

export interface UpdateBlogDto {
  title: string;
  description: string;
  images: string[] | null;
}

export interface CreateCommentDto {
  text: string;
}

export interface UpdateCommentDto {
  text: string;
}

export type VoteSign = 'Up' | 'Down';

export interface CastVoteDto {
  sign: VoteSign;
}

export interface MyVoteDto {
  sign: VoteSign | null;
}

export type FollowStatus = 'Follow' | 'Pending' | 'Following';

export interface FollowStatusDto {
  status: FollowStatus;
}

export interface SentFollowRequestDto {
  id: string;
  recipientId: string;
  createdAt: string;
  email: string | null;
}

export interface FollowedUserDto {
  userId: string;
  email: string | null;
}

export interface ReceivedFollowRequestDto {
  id: string;
  senderId: string;
  createdAt: string;
  email: string | null;
}

export interface FollowerDto {
  userId: string;
  isFollowedBack: boolean;
  email: string | null;
}

export interface FollowableUserDto {
  userId: string;
  email: string | null;
  status: FollowStatus;
}
export type ClubStatus = 'Active' | 'Closed';

export interface ClubDto {
  id: string;
  ownerId: string;
  name: string;
  description: string;
  images: string[];
  status: ClubStatus;
}

export interface CreateClubDto {
  name: string;
  description: string;
  images: string[];
}

export interface UpdateClubDto {
  name: string;
  description: string;
  images: string[];
}

export type ClubMembershipStatus = 'None' | 'Pending' | 'Member' | 'Closed';

export type ClubRole = 'Member' | 'Moderator' | 'Owner';

export interface ClubMembershipDto {
  status: ClubMembershipStatus;
  role: ClubRole | null;
}

export interface ClubJoinRequestDto {
  userId: string;
  userEmail: string | null;
  sentAt: string;
}

export interface ClubMemberDto {
  userId: string;
  userEmail: string | null;
  role: ClubRole;
}

export type ConversationRole = 'Participant' | 'Privileged';

export interface ConversationParticipantDto {
  userId: string;
  userEmail: string | null;
  role: ConversationRole;
  mutedUntil: string | null;
  isPermanentlyMuted: boolean;
}

export interface ConversationDto {
  id: string;
  contextType: string;
  contextId: string | null;
  participants: ConversationParticipantDto[];
  createdAt: string;
  canMessage: boolean;
}

export interface ConversationSummaryDto {
  id: string;
  otherParticipantId: string;
  otherParticipantEmail: string | null;
  lastMessageContent: string | null;
  lastMessageAt: string;
  isLastMessageDeleted: boolean;
  unreadCount: number;
}

export type MessageAttachmentType = 'Tour' | 'Blog';

export interface MessageAttachmentDto {
  type: MessageAttachmentType;
  referenceId: string;
  isAvailable: boolean;
  name: string | null;
  description: string | null;
}

export interface ChatMessageDto {
  id: string;
  conversationId: string;
  authorId: string;
  content: string | null;
  createdAt: string;
  isDeleted: boolean;
  deletedAt: string | null;
  isRead: boolean;
  isEdited: boolean;
  attachment: MessageAttachmentDto | null;
}

export interface MessageCursorDto {
  createdAt: string;
  id: string;
}

export interface MessagePageDto {
  items: ChatMessageDto[];
  nextCursor: MessageCursorDto | null;
  hasMore: boolean;
}

export interface ConversationUserDto {
  userId: string;
  email: string | null;
  canMessage: boolean;
}

export interface UserSearchPageDto {
  items: ConversationUserDto[];
  totalCount: number;
}

export interface SendAttachmentDto {
  type: MessageAttachmentType;
  referenceId: string;
}

export interface SendMessageDto {
  content: string;
  attachment: SendAttachmentDto | null;
}

export interface EditMessageDto {
  content: string;
}

export interface AttachmentOptionDto {
  id: string;
  name: string;
}

export interface ClubInvitationDto {
  userId: string;
  userEmail: string | null;
  sentAt: string;
}

export interface InviteDto {
  email: string;
}

export interface ReceivedClubInvitationDto {
  clubId: string;
  clubName: string;
  sentAt: string;
}

export interface ExperienceMomentDto {
  image: string;
  description: string;
}

export interface PublishExperienceDto {
  tourId: string;
  story: string;
  rating: number;
  moments: ExperienceMomentDto[];
}

export interface MyExperienceDto {
  id: string;
  tourName: string;
  rating: number;
  createdAt: string;
}

export interface TourOpenForWritingDto {
  tourId: string;
  tourName: string;
}

export interface ExperienceDto {
  id: string;
  tourId: string;
  tourName: string;
  story: string;
  rating: number;
  moments: ExperienceMomentDto[];
  createdAt: string;
}

export type RecommendationSource = 'Tags' | 'Clubs';

export interface LatestExperienceDto {
  experienceId: string;
  tourName: string;
  rating: number;
}

export interface CompanionRecommendationDto {
  userId: string;
  email: string | null;
  source: RecommendationSource;
  sharedTags: string[];
  sharedClubNames: string[];
  latestExperience: LatestExperienceDto | null;
}

export interface CompanionRecommendationsDto {
  hasCompletedTours: boolean;
  recommendations: CompanionRecommendationDto[];
}

export interface RatingCountDto {
  rating: number;
  experienceCount: number;
}

export interface MyExperienceStatisticsDto {
  experienceCount: number;
  momentCount: number;
  averageRating: number | null;
  highestRatedTourName: string | null;
  ratingDistribution: RatingCountDto[];
}

export type StoryReferenceType = 'Tour' | 'Challenge' | 'Blog';

export interface PublishStoryDto {
  image: string;
  referenceType: StoryReferenceType;
  referenceId: string;
}

export interface MyStoryDto {
  id: string;
  image: string;
  referenceType: StoryReferenceType;
  referenceId: string;
  referenceName: string;
  publishedAt: string;
  isActive: boolean;
  isHighlight: boolean;
  viewCount: number;
  likeCount: number;
}

export interface StoryInsightsDto {
  image: string;
  viewCount: number;
  likeCount: number;
  users: StoryInsightUserDto[];
}

export interface StoryInsightUserDto {
  userId: string;
  email: string | null;
  hasLiked: boolean;
}

export interface StoryReferenceOptionDto {
  id: string;
  name: string;
}

export interface StoryReferenceOptionsDto {
  tours: StoryReferenceOptionDto[];
  challenges: StoryReferenceOptionDto[];
  blogs: StoryReferenceOptionDto[];
}

export interface FollowedStoryAuthorDto {
  userId: string;
  email: string | null;
  hasUnviewedStories: boolean;
  latestStoryPublishedAt: string;
  latestStoryImage: string;
}

export interface StoryDto {
  id: string;
  authorId: string;
  authorEmail: string | null;
  image: string;
  referenceType: StoryReferenceType;
  referenceId: string;
  referenceName: string;
  publishedAt: string;
  isViewed: boolean;
  isLiked: boolean;
}

export type CollectionTag =
  | 'Nature'
  | 'Adventure'
  | 'Gastronomy'
  | 'Culture'
  | 'SoloTravel'
  | 'BudgetTravel'
  | 'FamilyTravel'
  | 'TravelWithFriends'
  | 'Relaxation';

export type CollectionStatus = 'Published' | 'Withdrawn';

export interface MyCollectionDto {
  id: string;
  name: string;
  tags: CollectionTag[];
  status: CollectionStatus;
}

export interface TravelCollectionGroupDto {
  tourId: string;
  tourName: string;
  coverImage: string;
  storyCount: number;
  collection: MyCollectionDto | null;
}

export interface CollectionStoryDto {
  id: string;
  image: string;
  publishedAt: string;
}

export interface PublishCollectionDto {
  tourId: string;
  name: string;
  tags: CollectionTag[];
}

export interface EditCollectionDto {
  name: string;
  tags: CollectionTag[];
}

export interface PublicCollectionDto {
  id: string;
  name: string;
  authorId: string;
  authorEmail: string | null;
  tourName: string;
  tags: CollectionTag[];
  coverImage: string;
  storyCount: number;
}

export interface PublicCollectionFilterDto {
  tourId: string | null;
  tags: CollectionTag[];
}

export interface CollectionTourDto {
  tourId: string;
  tourName: string;
}

export interface PublicCollectionStoryDto {
  id: string;
  image: string;
  publishedAt: string;
  isLiked: boolean;
}

export interface PublicCollectionStoriesDto {
  authorId: string;
  tourId: string;
  tourName: string;
  followsAuthor: boolean;
  stories: PublicCollectionStoryDto[];
}

export interface DestinationDto {
  name: string;
  latitude: number;
  longitude: number;
}

export interface CreateTripDto {
  name: string | null;
  destination: DestinationDto;
  startDate: string;
  endDate: string;
  inviteeIds: string[] | null;
}

export interface UpdateTripDto {
  name: string | null;
  startDate: string;
  endDate: string;
}

export interface MyTripDto {
  id: string;
  name: string | null;
  destination: DestinationDto;
  startDate: string;
  endDate: string;
  isCreator: boolean;
}

export interface TripMemberDto {
  userId: string;
  email: string | null;
}

export interface TripDto {
  id: string;
  ownerId: string;
  name: string | null;
  destination: DestinationDto;
  startDate: string;
  endDate: string;
  members: TripMemberDto[];
}

export interface InviteFriendsDto {
  inviteeIds: string[];
}

export interface TripInvitationDto {
  userId: string;
  userEmail: string | null;
  sentAt: string;
}

export interface ReceivedTripInvitationDto {
  tripId: string;
  ownerId: string;
  ownerEmail: string | null;
  tripName: string | null;
  destination: DestinationDto;
  startDate: string;
  endDate: string;
}

export interface AvailableTourKeyPointDto {
  name: string;
  latitude: number;
  longitude: number;
}

export interface AvailableTourDto {
  tourId: string;
  name: string;
  difficulty: string;
  lengthInKilometers: number;
  keyPoints: AvailableTourKeyPointDto[];
  isProposed: boolean;
}

export interface ProposedTourDto {
  tourId: string;
  name: string | null;
  difficulty: string | null;
  lengthInKilometers: number | null;
}

export interface ProposedLocationDto {
  name: string;
  latitude: number | null;
  longitude: number | null;
}

export interface ActivityProposalDto {
  id: string;
  proposerId: string;
  proposerEmail: string | null;
  tour: ProposedTourDto | null;
  location: ProposedLocationDto | null;
  voteCount: number;
  hasMyVote: boolean;
}

export interface ProposeTourDto {
  tourId: string;
}

export interface ProposeLocationDto {
  name: string;
  latitude: number | null;
  longitude: number | null;
}

export interface ScheduledActivityDto {
  proposalId: string;
  date: string;
  startTime: string;
  name: string | null;
  latitude: number | null;
  longitude: number | null;
}

export interface UnscheduledProposalDto {
  proposalId: string;
  name: string | null;
  latitude: number | null;
  longitude: number | null;
  voteCount: number;
}

export interface TripScheduleDto {
  startDate: string;
  endDate: string;
  destination: DestinationDto;
  scheduledActivities: ScheduledActivityDto[];
  unscheduledProposals: UnscheduledProposalDto[];
}

export interface ScheduleActivityDto {
  proposalId: string;
  date: string;
  startTime: string;
}

export interface MoveActivityDto {
  date: string;
  startTime: string;
}

export interface AudienceOfferDto {
  authorId: string;
  authorEmail: string | null;
  tourId: string;
  tourName: string;
  tourCompletedAt: string;
}

export interface MyAudienceDto {
  authorId: string;
  authorEmail: string | null;
  originTourId: string;
  originTourName: string | null;
  joinedAt: string;
}

export type AudienceCircle = 'Returning' | 'OneTour';

export interface AudienceTourDto {
  tourId: string;
  tourName: string | null;
}

export interface AudienceMemberDto {
  touristId: string;
  email: string | null;
  joinedAt: string;
  circle: AudienceCircle;
  completedTours: AudienceTourDto[];
}

export interface AudienceOverviewDto {
  memberCount: number;
  returningCount: number;
  oneTourCount: number;
  newInLast30DaysCount: number;
  topOriginTours: AudienceTourDto[];
  averageRating: number | null;
  members: AudienceMemberDto[];
}

export interface AnnounceTourDto {
  tourId: string;
  text: string;
}

export interface AnnounceableTourDto {
  tourId: string;
  tourName: string;
}

export interface MyAnnouncementDto {
  id: string;
  tourId: string;
  tourName: string | null;
  text: string;
  sentAt: string;
  receivedCount: number;
  readCount: number;
  startedCount: number;
  completedCount: number;
}
