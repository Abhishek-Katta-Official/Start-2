export interface Conversation {
  id: string;
  conversationNumber: string;
  otherMemberUserId: string;
  status: 'Active' | 'Suspended' | 'UnderReview' | 'Closed';
  statusReason: string | null;
  openedOn: string;
  lastMessageOn: string | null;
  lastMessagePreview: string | null;
  lastSequence: number;
  lastReadSequence: number;
  unreadCount: number;
  isMuted: boolean;
  isArchived: boolean;
  isPinned: boolean;
  canSend: boolean;
  counterpartDeliveredSequence: number;
}
