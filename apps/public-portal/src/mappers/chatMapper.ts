import type { ChatMessage, Conversation } from '@matrimony/api-client';
import type { ChatDeliveryState } from '../types/ChatDeliveryState';

const formatMoment = (value: string) => new Date(value).toLocaleString(undefined, { day: 'numeric', month: 'short', hour: '2-digit', minute: '2-digit' });

const statusNotes: Record<Conversation['status'], string | null> = {
  Active: null,
  Suspended: 'This conversation is paused. Messages cannot be sent right now.',
  UnderReview: 'This conversation is under review by our safety team.',
  Closed: 'This conversation is closed.',
};

export function describeConversationMeta(conversation: Conversation): string {
  return [
    conversation.unreadCount > 0 ? `${conversation.unreadCount} unread` : null,
    conversation.lastMessageOn ? formatMoment(conversation.lastMessageOn) : `Opened ${formatMoment(conversation.openedOn)}`,
    conversation.status === 'Active' ? null : conversation.status,
  ]
    .filter(Boolean)
    .join(' · ');
}

export function describeConversationPreview(conversation: Conversation): string {
  return conversation.lastMessagePreview ?? 'No messages yet. Say hello.';
}

export function describeConversationNote(conversation: Conversation): string | null {
  return statusNotes[conversation.status];
}

export function describeMessageMeta(message: ChatMessage): string {
  return [
    message.isMine ? 'You' : null,
    formatMoment(message.sentOn),
    message.editedOn ? 'edited' : null,
    message.isDelegated ? 'sent by a family member' : null,
  ]
    .filter(Boolean)
    .join(' · ');
}

export function describeMessageLabel(message: ChatMessage, deliveryState?: ChatDeliveryState): string {
  return [message.isMine ? 'You' : 'Them', formatMoment(message.sentOn), deliveryState, describeMessageText(message)].filter(Boolean).join(', ');
}

export function describeMessageText(message: ChatMessage): string {
  return message.status === 'Deleted' ? 'This message was deleted.' : message.text ?? '';
}
