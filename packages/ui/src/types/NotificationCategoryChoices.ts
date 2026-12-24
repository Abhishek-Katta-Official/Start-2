import type { NotificationChannelChoice } from './NotificationChannelChoice';

export interface NotificationCategoryChoices {
  key: string;
  title: string;
  description: string;
  choices: readonly NotificationChannelChoice[];
}
