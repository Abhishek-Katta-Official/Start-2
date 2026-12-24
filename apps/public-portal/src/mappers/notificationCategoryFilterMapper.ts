import type { NotificationCategory } from '@matrimony/api-client';
import { notificationCategories } from '../constants/notificationCategories';

const everyCategory = 'All categories';
const categories = Object.keys(notificationCategories) as NotificationCategory[];

export const notificationFilterOptions = [everyCategory, ...categories.map((category) => notificationCategories[category].title)];

export const mapFilterLabel = (category: NotificationCategory | null) => (category ? notificationCategories[category].title : everyCategory);

export const mapFilterCategory = (label: string | undefined): NotificationCategory | null =>
  categories.find((category) => notificationCategories[category].title === label) ?? null;
