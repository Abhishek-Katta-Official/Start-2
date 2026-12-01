import type { ProfileCard } from '@matrimony/api-client';

export interface EngageableCandidatesProps {
  candidates: ProfileCard[];
  onShortlist: (candidate: ProfileCard) => void;
  onSend: (candidate: ProfileCard) => void;
}
