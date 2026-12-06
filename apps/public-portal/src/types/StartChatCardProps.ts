import type { InterestConnection } from '@matrimony/api-client';

export interface StartChatCardProps {
  connection: InterestConnection;
  onStart: (otherUserId: string) => void;
}
