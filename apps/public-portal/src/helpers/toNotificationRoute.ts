import { notificationRoutes } from '../constants/notificationRoutes';

const matchesRoute = (route: string, deepLink: string) => new RegExp(`^${route.replace('{id}', '[A-Za-z0-9-]+')}$`).test(deepLink);

export const toNotificationRoute = (deepLink: string | null): string | null =>
  deepLink !== null && notificationRoutes.some((route) => matchesRoute(route, deepLink)) ? deepLink : null;
