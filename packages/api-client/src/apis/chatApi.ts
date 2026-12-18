import { apiUrl } from '../apiUrl';
import { toQueryString } from '../request/toQueryString';
import { requestJson } from '../requestJson';
import type { ChatMessage } from '../types/ChatMessage';
import type { ChatMessagePage } from '../types/ChatMessagePage';
import type { ChatMessageQuery } from '../types/ChatMessageQuery';
import type { ChatReportRequest } from '../types/ChatReportRequest';
import type { Conversation } from '../types/Conversation';
import type { ConversationPreferenceRequest } from '../types/ConversationPreferenceRequest';

const chatUrl = (path: string, query: object = {}) => {
  const search = toQueryString(query);
  return apiUrl(`chat${path}${search ? `?${search}` : ''}`);
};
const send = <TResponse>(path: string, method: string, body: unknown, memberUserId?: string) =>
  requestJson<TResponse>(chatUrl(path, { memberUserId }), { method, body: JSON.stringify(body) });

export const chatApi = {
  listConversations: (memberUserId?: string) => requestJson<Conversation[]>(chatUrl('/conversations', { memberUserId })),
  openConversation: (otherMemberUserId: string, memberUserId?: string) => send<Conversation>('/conversations', 'POST', { otherMemberUserId }, memberUserId),
  findConversation: (conversationId: string, memberUserId?: string) => requestJson<Conversation>(chatUrl(`/conversations/${conversationId}`, { memberUserId })),
  listMessages: (conversationId: string, query: ChatMessageQuery = {}, memberUserId?: string) =>
    requestJson<ChatMessagePage>(chatUrl(`/conversations/${conversationId}/messages`, { ...query, memberUserId })),
  sendMessage: (conversationId: string, clientMessageId: string, text: string, memberUserId?: string) =>
    send<ChatMessage>(`/conversations/${conversationId}/messages`, 'POST', { clientMessageId, text }, memberUserId),
  editMessage: (messageId: string, text: string, memberUserId?: string) => send<ChatMessage>(`/messages/${messageId}`, 'PUT', { text }, memberUserId),
  deleteMessage: (messageId: string, memberUserId?: string) => requestJson<ChatMessage>(chatUrl(`/messages/${messageId}`, { memberUserId }), { method: 'DELETE' }),
  markRead: (conversationId: string, upToSequence: number, memberUserId?: string) => send<Conversation>(`/conversations/${conversationId}/read`, 'POST', { upToSequence }, memberUserId),
  markDelivered: (conversationId: string, upToSequence: number, memberUserId?: string) =>
    send<Conversation>(`/conversations/${conversationId}/delivered`, 'POST', { upToSequence }, memberUserId),
  updatePreferences: (conversationId: string, request: ConversationPreferenceRequest, memberUserId?: string) =>
    send<Conversation>(`/conversations/${conversationId}/preferences`, 'PUT', request, memberUserId),
  close: (conversationId: string, reason: string | null, memberUserId?: string) => send<Conversation>(`/conversations/${conversationId}/close`, 'POST', { reason }, memberUserId),
  report: (conversationId: string, request: ChatReportRequest, memberUserId?: string) =>
    send<{ safetyReportId: string }>(`/conversations/${conversationId}/reports`, 'POST', request, memberUserId),
};
