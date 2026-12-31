export type TourDifficulty = 'Easy' | 'Moderate' | 'Hard';

export type TourStatus = 'Draft' | 'Published' | 'Archived';

export type TransportMode = 'Walking' | 'Bicycle' | 'Car';

export interface TransportTimeDto {
  transport: TransportMode;
  minutes: number;
}

export interface RecommendedGroupSizeDto {
  min: number;
  max: number;
}

export interface DemandZonePositionDto {
  row: number;
  column: number;
}

export interface TourDto {
  id: string;
  authorId: string;
  name: string;
  description: string;
  difficulty: TourDifficulty;
  tags: string[];
  status: TourStatus;
  publishedAt: string | null;
  archivedAt: string | null;
  transportTimes: TransportTimeDto[];
  recommendedGroupSize: RecommendedGroupSizeDto;
}

export interface CreateTourDto {
  name: string;
  description: string;
  difficulty: TourDifficulty;
  tags: string[];
  recommendedGroupSize: RecommendedGroupSizeDto;
  questionnaireId: string | null;
  demandZone: DemandZonePositionDto | null;
}

export interface TourPreferenceDto {
  difficulties: TourDifficulty[];
  transport: TransportMode;
  tags: string[];
  applyToSearch: boolean;
}

export interface TourPriceDto {
  isFree: boolean;
  amount: number | null;
}

export interface PublishTourDto {
  price: TourPriceDto | null;
}

export interface LocationDto {
  latitude: number;
  longitude: number;
}

export interface KeyPointDto {
  id: string;
  order: number;
  name: string;
  description: string;
  image: string;
  secret: string | null;
  location: LocationDto;
  isVisibleWithoutPurchase: boolean;
}

export interface TourKeyPointsDto {
  status: TourStatus;
  keyPoints: KeyPointDto[];
  lengthInKilometers: number;
  questionnaireId: string | null;
  demandZoneCenter: LocationDto | null;
}

export interface SaveKeyPointDto {
  name: string;
  description: string;
  image: string;
  secret: string | null;
  location: LocationDto;
  isVisibleWithoutPurchase: boolean;
  lengthInKilometers: number;
}

export interface RemoveKeyPointDto {
  lengthInKilometers: number;
}

export interface KeyPointPreviewDto {
  id: string;
  name: string;
  description: string;
  image: string;
  location: LocationDto;
}

export interface TourPreviewDto {
  id: string;
  name: string;
  description: string;
  difficulty: TourDifficulty;
  tags: string[];
  recommendedGroupSize: RecommendedGroupSizeDto;
  lengthInKilometers: number;
  transportTimes: TransportTimeDto[];
  keyPoints: KeyPointPreviewDto[];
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
  tourName: string;
  contextType: string;
  contextId: string | null;
  participants: ConversationParticipantDto[];
  createdAt: string;
}

export interface ChatMessageDto {
  id: string;
  conversationId: string;
  authorId: string;
  content: string | null;
  createdAt: string;
  isDeleted: boolean;
  deletedAt: string | null;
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

export interface SendMessageDto {
  content: string;
}

export type MuteDuration =
  | 'FifteenMinutes'
  | 'OneHour'
  | 'TwentyFourHours'
  | 'Permanent';

export interface MuteParticipantDto {
  participantId: string;
  duration: MuteDuration;
}

export interface NextKeyPointDto {
  name: string;
  description: string;
  image: string;
  location: LocationDto;
}

export type TourExecutionStatus = 'Active' | 'Completed' | 'Abandoned';

export interface UnlockedKeyPointDto {
  name: string;
  location: LocationDto;
  secret: string | null;
}

export interface TourExecutionDto {
  id: string;
  tourId: string;
  status: TourExecutionStatus;
  nextKeyPoint: NextKeyPointDto | null;
  lastReachedKeyPoint: UnlockedKeyPointDto | null;
}

export type KeyPointStatus = 'Reached' | 'Remaining' | 'Missed';

export interface ExecutionKeyPointDto {
  name: string;
  location: LocationDto;
  status: KeyPointStatus;
  reachedAt: string | null;
}

export interface TourExecutionDetailsDto {
  status: TourExecutionStatus;
  startedAt: string;
  pathSegments: LocationDto[][];
  distanceInMeters: number | null;
  keyPoints: ExecutionKeyPointDto[];
}

export interface MyExecutionDto {
  id: string;
  tourName: string;
  status: TourExecutionStatus;
  startedAt: string;
  durationInSeconds: number;
  completionPercentage: number;
}

export interface ExecutionStatisticsDto {
  completedTourCount: number;
  abandonedTourCount: number;
  completionPercentage: number | null;
  totalKilometers: number;
  averageCompletedDurationInSeconds: number | null;
  favoriteTags: string[];
}

export type QuestionnaireStatus = 'Draft' | 'Published' | 'Closed';

export interface QuestionnaireDto {
  id: string;
  name: string;
  description: string;
  status: QuestionnaireStatus;
}

export interface CreateQuestionnaireDto {
  name: string;
  description: string;
}

export interface TourReviewDto {
  id: string;
  rating: number;
  comment: string;
  images: string[];
  completionPercentage: number;
  createdAt: string;
  lastModifiedAt: string | null;
}

export interface MyReviewStateDto {
  isPurchased: boolean;
  review: TourReviewDto | null;
  canWriteOrEdit: boolean;
  refusalReason: string | null;
}

export interface SaveTourReviewDto {
  rating: number;
  comment: string;
  images: string[];
}

export type TourReviewSort = 'Newest' | 'Oldest' | 'HighestRating' | 'LowestRating';

export interface RatingCountDto {
  rating: number;
  count: number;
}

export interface TourReviewSummaryDto {
  averageRating: number | null;
  totalCount: number;
  distribution: RatingCountDto[];
}

export interface PublicTourReviewDto {
  id: string;
  touristId: string;
  authorEmail: string | null;
  rating: number;
  comment: string;
  images: string[];
  completionPercentage: number;
  createdAt: string;
}

export interface PublishedQuestionnaireDto {
  id: string;
  name: string;
  answered: boolean;
}

export interface QuestionnaireAnswerDto {
  difficulties: TourDifficulty[];
  tags: string[];
  location: LocationDto;
  transport: TransportMode | null;
}

export interface OpenQuestionnaireDto {
  id: string;
  name: string;
  description: string;
  answer: QuestionnaireAnswerDto | null;
}

export interface SaveQuestionnaireAnswerDto {
  difficulties: TourDifficulty[];
  tags: string[];
  location: LocationDto;
  transport: TransportMode | null;
}

export interface DifficultyVoteDto {
  difficulty: TourDifficulty;
  count: number;
}

export interface TagVoteDto {
  tag: string;
  count: number;
}

export interface TransportVoteDto {
  transport: TransportMode;
  count: number;
}

export interface MostRequestedAreaDto {
  center: LocationDto;
  answerCount: number;
}

export interface SubmittedAnswerDto {
  difficulties: TourDifficulty[];
  tags: string[];
  location: LocationDto;
  transport: TransportMode | null;
  submittedAt: string;
}

export interface TourSuggestionDto {
  difficulty: TourDifficulty;
  tags: string[];
  center: LocationDto;
}

export interface QuestionnaireResultsDto {
  id: string;
  name: string;
  description: string;
  status: QuestionnaireStatus;
  answerCount: number;
  difficultyVotes: DifficultyVoteDto[];
  tagVotes: TagVoteDto[];
  transportVotes: TransportVoteDto[];
  withoutTransportCount: number;
  mostRequestedArea: MostRequestedAreaDto | null;
  tourSuggestion: TourSuggestionDto | null;
  answers: SubmittedAnswerDto[];
}

export interface LocationSearchDto {
  latitude: number;
  longitude: number;
  radiusKilometers: number;
  difficulties: TourDifficulty[];
  tags: string[];
  minPrice: number | null;
  maxPrice: number | null;
}

export interface RecordLocationSearchDto {
  search: LocationSearchDto;
  resultCount: number;
}

export interface TourNearLocationDto {
  id: string;
  name: string;
  difficulty: TourDifficulty;
  tags: string[];
  price: number | null;
  distanceInMeters: number;
  nearestKeyPoint: LocationDto;
}

export interface DemandZoneDto {
  row: number;
  column: number;
  south: number;
  west: number;
  north: number;
  east: number;
}

export interface HighlightedZoneDto {
  zone: DemandZoneDto;
  searchCount: number;
}

export interface PriceRangeDto {
  minimum: number | null;
  maximum: number | null;
}

export interface DemandSummaryDto {
  searchCount: number;
  averageResultCount: number | null;
  mostCommonDifficulties: TourDifficulty[];
  mostCommonTags: string[];
  mostCommonPriceRanges: PriceRangeDto[];
}

export interface WeeklyDemandDto {
  weekStart: string;
  searchCount: number;
}

export interface ZoneDemandDto {
  zone: DemandZoneDto;
  summary: DemandSummaryDto;
  weeks: WeeklyDemandDto[];
}

export interface DemandTourSuggestionDto {
  difficulty: TourDifficulty | null;
  tags: string[];
}

export interface ZoneCoverageDto {
  zone: DemandZoneDto;
  firstPublishedAt: string;
  searchCountBefore: number;
  searchCountAfter: number;
}
