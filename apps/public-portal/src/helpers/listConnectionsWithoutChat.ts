import type { Conversation, InterestConnection } from '@matrimony/api-client';

export function listConnectionsWithoutChat(connections: readonly InterestConnection[] = [], conversations: readonly Conversation[] = []): InterestConnection[] {
  const chatting = new Set(conversations.map((conversation) => conversation.otherMemberUserId));
  return connections.filter((connection) => connection.status === 'Active' && !chatting.has(connection.otherUserId));
}
