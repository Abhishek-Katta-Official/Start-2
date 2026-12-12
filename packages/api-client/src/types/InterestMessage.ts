export interface InterestMessage {
  id: string;
  messageType: 'Introduction' | 'InformationRequest' | 'InformationResponse' | 'Decline';
  direction: 'Received' | 'Sent';
  text: string;
  reasonCode: string | null;
  sentOn: string;
  isWrittenOnBehalf: boolean;
}
