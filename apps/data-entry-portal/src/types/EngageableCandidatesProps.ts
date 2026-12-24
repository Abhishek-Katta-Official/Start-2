import type { ProfileCard } from '@matrimony/api-client';

export interface EngageableCandidatesProps {
  candidates: ProfileCard[];
  onShortlist: (candidate: ProfileCard) => void;
  canSend: boolean;
  canShortlist: boolean;
  onSend: (candidate: ProfileCard) => void;
}
