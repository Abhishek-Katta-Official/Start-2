import { profileBadgeTones } from '../constants/profileBadgeTones';

export function toBadgeTone(badge: string) {
  return profileBadgeTones[badge as keyof typeof profileBadgeTones] ?? 'pending';
}
