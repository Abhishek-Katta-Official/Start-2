export interface ChatMessage {
  id: string;
  sequence: number;
  senderMemberUserId: string;
  isMine: boolean;
  isDelegated: boolean;
  messageType: 'Text' | 'SystemEvent';
  text: string | null;
  status: 'Sent' | 'Deleted';
  sentOn: string;
  editedOn: string | null;
  clientMessageId: string;
}
