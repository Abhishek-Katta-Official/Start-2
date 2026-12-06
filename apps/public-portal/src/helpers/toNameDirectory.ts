import type { InterestConnection } from '@matrimony/api-client';

export function toNameDirectory(connections: readonly InterestConnection[] = []): Record<string, string> {
  return Object.fromEntries(connections.map((connection) => [connection.otherUserId, connection.otherDisplayName]));
}
