export type ChallengeStatus = 'Draft' | 'Published' | 'Retired' | 'Archived';

export interface DailyTimeWindowDto {
  start: string;
  end: string;
}

export interface LocationDto {
  latitude: number;
  longitude: number;
}

export type ChallengeTheme = 'Action' | 'Calm' | 'Food' | 'Sights';

export interface ThemeAndDurationDto {
  theme: ChallengeTheme;
  durationInMinutes: number;
}

export interface SocialChallengeDto {
  id: string;
  name: string;
  status: ChallengeStatus;
  timeWindow: DailyTimeWindowDto;
  requiredPeople: number;
  rangeInMeters: number;
  xp: number;
  exitMessage: string;
  location: LocationDto | null;
  createdAt: string;
}

export interface CreateSocialChallengeDto {
  name: string;
  timeWindow: DailyTimeWindowDto;
  requiredPeople: number;
  rangeInMeters: number;
  xp: number;
  exitMessage: string;
  location: LocationDto | null;
}

export interface UpdateSocialChallengeDto {
  name: string;
  timeWindow: DailyTimeWindowDto;
  requiredPeople: number;
  rangeInMeters: number;
  xp: number;
  exitMessage: string;
  location: LocationDto | null;
}

export interface AnswerOptionDto {
  text: string;
  isCorrect: boolean;
}

export interface QuestionDto {
  text: string;
  options: AnswerOptionDto[];
}

export interface QuizDto {
  id: string;
  name: string;
  instructions: string;
  xp: number;
  status: ChallengeStatus;
  questions: QuestionDto[];
  location: LocationDto | null;
  themeAndDuration: ThemeAndDurationDto | null;
}

export interface CreateQuizDto {
  name: string;
  instructions: string;
  xp: number;
  questions: QuestionDto[];
  location: LocationDto | null;
  themeAndDuration: ThemeAndDurationDto;
}

export interface UpdateQuizDto {
  name: string;
  instructions: string;
  xp: number;
  questions: QuestionDto[];
  location: LocationDto | null;
  themeAndDuration: ThemeAndDurationDto;
}

export interface QuestionForSolvingDto {
  text: string;
  options: string[];
}

export interface QuizForSolvingDto {
  id: string;
  name: string;
  instructions: string;
  questions: QuestionForSolvingDto[];
}

export interface SelectedAnswerDto {
  questionIndex: number;
  optionIndex: number;
}

export interface SubmitAttemptDto {
  position: LocationDto;
  answers: SelectedAnswerDto[];
}

export interface XpAwardDto {
  awardedXp: number;
  totalXp: number;
  level: number;
  title: string;
  raisedLevel: boolean;
  coins: number;
}

export interface ExplorerLevelDto {
  totalXp: number;
  level: number;
  title: string;
  levelThreshold: number;
  nextLevelThreshold: number | null;
}

export interface CoinBalanceDto {
  balance: number;
}

export type CoinReasonKind =
  'StartingBalance' | 'Challenge' | 'Plan' | 'ApprovedSpot' | 'UnlockedEpisode';

export interface CoinChangeDto {
  amount: number;
  reasonKind: CoinReasonKind;
  reasonName: string | null;
  occurredAt: string | null;
}

export interface PartiallySolvedQuizDto {
  id: string;
  name: string;
  earnedXp: number;
  quizXp: number;
}

export interface QuizAttemptResultDto {
  correctAnswers: number;
  questionCount: number;
  awardedXp: number;
  earnedXp: number;
  quizXp: number;
  solvedQuiz: boolean;
  xpAward: XpAwardDto | null;
  planBonus: XpAwardDto | null;
}

export interface HiddenPointDto {
  image: string;
  location: LocationDto;
}

export interface LocationChallengeDto {
  id: string;
  name: string;
  xp: number;
  status: ChallengeStatus;
  hiddenPoints: HiddenPointDto[];
  location: LocationDto | null;
  createdAt: string;
  themeAndDuration: ThemeAndDurationDto | null;
}

export interface CreateLocationChallengeDto {
  name: string;
  xp: number;
  hiddenPoints: HiddenPointDto[];
  location: LocationDto | null;
  themeAndDuration: ThemeAndDurationDto;
}

export interface UpdateLocationChallengeDto {
  name: string;
  xp: number;
  hiddenPoints: HiddenPointDto[];
  location: LocationDto | null;
  themeAndDuration: ThemeAndDurationDto;
}

export type ChallengeKind = 'Quiz' | 'SocialChallenge' | 'LocationChallenge' | 'GroupHunt';

export interface ChallengeOnMapDto {
  id: string;
  kind: ChallengeKind;
  name: string;
  xp: number;
  location: LocationDto;
  activationRadiusInMeters: number;
  isSolved: boolean;
  distanceInMeters: number | null;
  canActivate: boolean;
  groupHunt: GroupHuntOnMapSectionDto | null;
}

export interface GroupHuntOnMapSectionDto {
  description: string;
  meetingPointDescription: string;
  minGroupSize: number;
  maxGroupSize: number;
  waitingCount: number;
  isWaiting: boolean;
}

export type SolvingStatus = 'Active' | 'Left' | 'Solved' | 'Closed';

export interface SocialChallengeRunStateDto {
  id: string;
  name: string;
  location: LocationDto | null;
  rangeInMeters: number;
  timeWindowStart: string;
  timeWindowEnd: string;
  status: SolvingStatus;
  activeCount: number;
  requiredPeople: number;
  earnedXp: number | null;
  exitMessage: string | null;
  xpAward: XpAwardDto | null;
}

export interface AvailableLocationChallengeDto {
  id: string;
  name: string;
  location: LocationDto;
  xp: number;
  hasAttemptInProgress: boolean;
  isSolved: boolean;
  foundHiddenPointCount: number;
  hiddenPointCount: number;
}

export type AvailableLocationChallengeState = 'All' | 'Available' | 'InProgress' | 'Completed';

export type AvailableLocationChallengeSort = 'Name' | 'HighestXp';

export interface AttemptHiddenPointDto {
  id: string;
  image: string;
  isRevealed: boolean;
  location: LocationDto | null;
}

export interface LocationChallengeAttemptDto {
  id: string;
  name: string;
  center: LocationDto;
  radiusInMeters: number;
  hiddenPoints: AttemptHiddenPointDto[];
  completedAt: string | null;
  earnedXp: number | null;
  xpAward: XpAwardDto | null;
  planBonus: XpAwardDto | null;
}

export interface CompletedChallengeDto {
  touristId: string;
  challengeId: string;
  name: string;
  kind: ChallengeKind;
  earnedXp: number;
  solvedAt: string;
}

export type SpotCategory =
  'Viewpoint' | 'Mural' | 'Courtyard' | 'LocalShop' | 'HistoricSite' | 'Other';

export type SpotSuggestionStatus = 'Pending' | 'Approved' | 'Rejected';

export interface ClueDto {
  text: string | null;
  photo: string | null;
}

export interface SpotSuggestionDto {
  id: string;
  name: string;
  description: string;
  category: SpotCategory;
  photos: string[];
  clues: ClueDto[];
  submittedAt: string;
  status: SpotSuggestionStatus;
  rejectionReason: string | null;
}

export interface MySpotSuggestionsDto {
  suggestions: SpotSuggestionDto[];
  maxPending: number;
}

export interface EditSpotDto {
  name: string;
  description: string;
  category: SpotCategory;
  photos: string[];
  clues: ClueDto[];
}

export interface SuggestSpotDto {
  name: string;
  description: string;
  category: SpotCategory;
  location: LocationDto;
  photos: string[];
  clues: ClueDto[];
  position: LocationDto;
}

export type PlanOutcome = 'Plan' | 'NoChallengeFits' | 'RouteDoesNotFit';

export interface PlannedChallengeDto {
  id: string;
  kind: ChallengeKind;
  name: string;
  theme: ChallengeTheme;
  durationInMinutes: number;
  location: LocationDto;
}

export interface PlanSuggestionDto {
  challenges: PlannedChallengeDto[];
  walkingMinutes: number;
  challengeMinutes: number;
  outcome: PlanOutcome;
}

export interface PlanSuggestionQuery {
  startLatitude: number;
  startLongitude: number;
  endLatitude: number;
  endLongitude: number;
  availableMinutes: number;
  themes: ChallengeTheme[] | null;
  excludedIds: string[] | null;
}

export interface ActivePlanStepDto {
  challengeId: string;
  kind: ChallengeKind;
  name: string;
  location: LocationDto;
  isSolved: boolean;
}

export interface ActivePlanDto {
  id: string;
  start: LocationDto;
  end: LocationDto;
  deadline: string;
  steps: ActivePlanStepDto[];
  solvedCount: number;
  totalCount: number;
  nextChallengeId: string | null;
}

export type GamePlanStatus = 'Active' | 'Abandoned' | 'Succeeded' | 'Failed' | 'Cancelled';

export interface EndedPlanDto {
  id: string;
  status: GamePlanStatus;
  startedAt: string;
  endedAt: string | null;
  solvedCount: number;
  totalCount: number;
  bonusXp: number | null;
}

export type SpotSuggestionSort = 'Newest' | 'Distance';

export interface SpotSuggestionSearchDto {
  searchTerm: string | null;
  category: SpotCategory | null;
  status: SpotSuggestionStatus | null;
  submittedFrom: string | null;
  submittedTo: string | null;
  latitude: number | null;
  longitude: number | null;
  radiusInMeters: number | null;
  sort: SpotSuggestionSort;
  page: number;
  pageSize: number;
}

export interface SpotSuggestionSummaryDto {
  id: string;
  name: string;
  category: SpotCategory;
  submittedAt: string;
  status: SpotSuggestionStatus;
  location: LocationDto;
}

export interface NearbySpotBankEntryDto {
  id: string;
  name: string;
  location: LocationDto;
}

export interface NearbyChallengeDto {
  id: string;
  kind: ChallengeKind;
  name: string;
  status: ChallengeStatus;
  location: LocationDto;
}

export interface SpotSuggestionDetailDto {
  id: string;
  name: string;
  description: string;
  category: SpotCategory;
  location: LocationDto;
  photos: string[];
  clues: ClueDto[];
  submittedAt: string;
  status: SpotSuggestionStatus;
  rejectionReason: string | null;
  surroundingsRadiusInMeters: number;
  nearbySpotBankEntries: NearbySpotBankEntryDto[];
  nearbyChallenges: NearbyChallengeDto[];
}

export interface RejectSpotSuggestionDto {
  reason: string;
}

export interface GroupHuntDetailsDto {
  name: string;
  description: string;
  meetingPoint: LocationDto;
  meetingPointDescription: string;
  minGroupSize: number;
  maxGroupSize: number;
  xp: number;
}

export interface StationDto {
  id: string;
  number: number;
  location: LocationDto | null;
  radiusInMeters: number | null;
  photo: string | null;
  clues: ClueDto[];
  helpClue: ClueDto | null;
}

export interface GroupHuntDto {
  id: string;
  name: string;
  description: string;
  meetingPoint: LocationDto | null;
  meetingPointDescription: string;
  minGroupSize: number;
  maxGroupSize: number;
  xp: number;
  status: ChallengeStatus;
  createdAt: string;
  stations: StationDto[];
}

export interface GroupHuntSummaryDto {
  id: string;
  name: string;
  description: string;
  status: ChallengeStatus;
  minGroupSize: number;
  maxGroupSize: number;
  xp: number;
  stationCount: number;
  createdAt: string;
}

export interface StationContentDto {
  location: LocationDto | null;
  radiusInMeters: number | null;
  photo: string | null;
  clues: ClueDto[];
  helpClue: ClueDto | null;
}

export type StationMoveDirection = 'Up' | 'Down';

export interface MoveStationDto {
  direction: StationMoveDirection;
}

export interface StoryDetailsDto {
  name: string;
  xp: number;
  releaseGapInDays: number;
  finalText: string | null;
}

export interface StorySummaryDto {
  id: string;
  name: string;
  status: ChallengeStatus;
  episodeCount: number;
}

export interface EpisodeDto {
  id: string;
  number: number;
  title: string | null;
  storyPart: string | null;
  location: LocationDto | null;
  question: QuestionDto | null;
  price: number | null;
  missingParts: string[];
  releaseDay: number;
  releaseMoment: string | null;
}

export interface StoryDto {
  id: string;
  name: string;
  xp: number;
  releaseGapInDays: number;
  finalText: string | null;
  status: ChallengeStatus;
  firstPublishedAt: string | null;
  episodes: EpisodeDto[];
  missingForPublishing: string[];
  totalPrice: number;
  availableCoins: number;
}

export interface EpisodeContentDto {
  title: string | null;
  storyPart: string | null;
  location: LocationDto | null;
  question: QuestionDto | null;
  price: number | null;
}

export type EpisodeMoveDirection = 'Up' | 'Down';

export interface MoveEpisodeDto {
  direction: EpisodeMoveDirection;
}

export type StoryPlayState = 'NotStarted' | 'Started' | 'Finished';

export interface AvailableStoryDto {
  id: string;
  name: string;
  episodeCount: number;
  solvedEpisodeCount: number;
  state: StoryPlayState;
}

export type EpisodePlayState = 'Locked' | 'Unlocked' | 'Solved';

export interface EpisodeForPlayingDto {
  id: string;
  number: number;
  title: string;
  price: number | null;
  releaseMoment: string;
  state: EpisodePlayState;
  storyPart: string | null;
  location: LocationDto | null;
  metersToGo: number | null;
  question: QuestionForSolvingDto | null;
}

export interface StoryForPlayingDto {
  id: string;
  name: string;
  state: StoryPlayState;
  episodes: EpisodeForPlayingDto[];
  finalText: string | null;
  xpAward: XpAwardDto | null;
}

export interface SolveEpisodeDto {
  position: LocationDto;
  optionIndex: number;
}

export interface EpisodeStatisticsDto {
  number: number;
  title: string;
  unlockedCount: number;
  solvedCount: number;
  abandonedCount: number;
  isHighlighted: boolean;
}

export interface StoryStatisticsDto {
  storyName: string;
  startedCount: number;
  finishedCount: number;
  finishedPercentage: number | null;
  spentCoins: number;
  averageDuration: string | null;
  episodes: EpisodeStatisticsDto[];
}

export interface WaitingRoomHuntDto {
  id: string;
  name: string;
  meetingPoint: LocationDto;
  meetingAreaRadiusInMeters: number;
  meetingPointDescription: string;
  minGroupSize: number;
  maxGroupSize: number;
}

export interface GroupMemberDto {
  touristId: string;
  email: string;
}

export interface FormedGroupDto {
  runId: string;
  formedAt: string;
  members: GroupMemberDto[];
}

export type GroupHuntRunStatus = 'InProgress' | 'Succeeded';

export interface RunMemberDto {
  id: string;
  email: string;
  clueCount: number;
  waitingSecondsLeft: number | null;
}

export interface FoundStationDto {
  number: number;
  photo: string | null;
  foundAt: string;
}

export interface GroupHuntRunStateDto {
  id: string;
  huntId: string;
  huntName: string;
  status: GroupHuntRunStatus;
  activeStationNumber: number;
  stationCount: number;
  formedAt: string;
  completedAt: string | null;
  duration: string | null;
  members: RunMemberDto[];
  myClues: ClueDto[];
  foundStations: FoundStationDto[];
  xpAward: XpAwardDto | null;
}

export interface WaitingRoomDto {
  hunt: WaitingRoomHuntDto;
  waitingCount: number;
  isWaiting: boolean;
  formationDeadline: string | null;
  formedGroup: FormedGroupDto | null;
}

export type TeamOfferState =
  | 'CanAccept'
  | 'Waiting'
  | 'TeamFormed'
  | 'NotInFormedTeam'
  | 'AlreadyTogether'
  | 'NobodyElseAccepted'
  | 'HasFiveTeams'
  | 'TeamNoLongerExists'
  | 'Expired';

export interface TeamOfferMemberDto {
  id: string;
  email: string;
  isFollowed: boolean;
  hasAccepted: boolean;
}

export interface TeamOfferDto {
  runId: string;
  state: TeamOfferState;
  secondsLeft: number;
  teamId: string | null;
  teamName: string | null;
  members: TeamOfferMemberDto[];
}

export interface TeamSummaryDto {
  id: string;
  name: string;
  memberCount: number;
  formedAt: string;
}

export interface TeamMemberDto {
  id: string;
  email: string;
  isFollowed: boolean;
}

export interface TeamDto {
  id: string;
  name: string;
  formedAt: string;
  members: TeamMemberDto[];
}

export interface RenameTeamDto {
  name: string;
}

export interface InviteTeamDto {
  huntId: string;
}

export interface InvitableHuntDto {
  id: string;
  name: string;
  minGroupSize: number;
  maxGroupSize: number;
}

export type TeamInvitationStatus = 'Active' | 'Departed' | 'EndedWithoutDeparture';

export type NotFreeReason = 'PlayingHunt' | 'WaitingInRoom' | 'AcceptedAnotherInvitation' | 'SolvedHunt';

export interface InvitationResponseDto {
  touristId: string;
  isGoing: boolean;
}

export interface TeamInvitationDto {
  id: string;
  huntId: string;
  huntName: string;
  // False once an administrator deleted the hunt; huntName is then empty.
  huntExists: boolean;
  huntAcceptsPlayers: boolean;
  status: TeamInvitationStatus;
  secondsLeft: number;
  runId: string | null;
  isInvited: boolean;
  isInRun: boolean;
  responses: InvitationResponseDto[];
}

export interface TeamInvitationStateDto {
  invitation: TeamInvitationDto | null;
  reasonNotFree: NotFreeReason | null;
}
