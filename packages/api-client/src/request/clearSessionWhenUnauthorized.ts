import { sessionStore } from '../session/sessionStore';

export function clearSessionWhenUnauthorized(response: Response) {
  if (response.status === 401) {
    sessionStore.clear();
  }
}
