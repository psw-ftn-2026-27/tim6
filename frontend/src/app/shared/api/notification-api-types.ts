export interface NotificationDto {
  id: string;
  type: string;
  title: string;
  text: string;
  entityId: string | null;
  createdAt: string;
  isRead: boolean;
}

export interface NotificationCreatedDto {
  id: string;
  type: string;
  title: string;
  text: string;
  entityId: string | null;
}

export interface NotificationPreferenceDto {
  type: string;
  name: string;
  description: string;
  enabled: boolean;
}

export interface SetNotificationPreferenceDto {
  enabled: boolean;
}
