import type { ProfileCard } from '@matrimony/api-client';

export interface ReviewCardProps {
  card: ProfileCard;
  onApprove: () => void;
  onReject: () => void;
}
