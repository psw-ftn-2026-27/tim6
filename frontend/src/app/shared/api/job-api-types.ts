export type ScheduledJobStatus = 'Scheduled' | 'Succeeded' | 'Failed';

export interface JobAttemptDto {
  attemptedAt: string;
  error: string | null;
}

export interface ScheduledJobDto {
  id: string;
  jobName: string;
  entityId: string | null;
  scheduledFor: string;
  status: ScheduledJobStatus;
  isPeriodic: boolean;
  attempts: JobAttemptDto[];
}
