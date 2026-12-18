import { HttpTransportType, HubConnection, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import { readRealtimeAccessToken } from './readRealtimeAccessToken';
import { realtimeHubUrl } from './realtimeHubUrl';
import { realtimeRetryDelay } from './realtimeRetryDelay';
import { realtimeStatusStore } from './realtimeStatusStore';
import { realtimeTopicRegistry } from './realtimeTopicRegistry';
import { realtimeTopics } from './realtimeTopics';
import type { RealtimeEnvelope } from './types/RealtimeEnvelope';

const clientMethod = 'realtime';

const state = {
  connection: null as HubConnection | null,
  isWanted: false,
  hasConnected: false,
  attempt: 0,
  timer: undefined as ReturnType<typeof setTimeout> | undefined,
};

const notifyReconnected = (isReconnect: boolean) => {
  if (!isReconnect) return;
  realtimeTopicRegistry.dispatch({ topic: realtimeTopics.reconnected, payload: {}, occurredOn: new Date().toISOString() });
};

const scheduleReconnect = () => {
  if (!state.isWanted) return;
  state.timer = setTimeout(() => void connect(), realtimeRetryDelay(state.attempt));
  state.attempt += 1;
};

const markConnected = (connection: HubConnection) => {
  if (connection !== state.connection) return;
  realtimeStatusStore.set('connected');
  notifyReconnected(state.hasConnected);
  Object.assign(state, { attempt: 0, hasConnected: true });
};

const markClosed = (connection: HubConnection) => {
  if (connection !== state.connection) return;
  state.connection = null;
  realtimeStatusStore.set('offline');
  scheduleReconnect();
};

const buildConnection = (): HubConnection => {
  const connection = new HubConnectionBuilder()
    .withUrl(realtimeHubUrl(), { transport: HttpTransportType.WebSockets, skipNegotiation: true, accessTokenFactory: readRealtimeAccessToken })
    .configureLogging(LogLevel.None)
    .build();
  connection.on(clientMethod, (envelope: RealtimeEnvelope) => realtimeTopicRegistry.dispatch(envelope));
  connection.onclose(() => markClosed(connection));
  return connection;
};

async function connect() {
  if (!state.isWanted) return;
  const connection = buildConnection();
  state.connection = connection;
  realtimeStatusStore.set('connecting');
  await connection.start().then(() => markConnected(connection), () => markClosed(connection));
}

export const realtimeClient = {
  start: () => {
    if (state.isWanted) return;
    state.isWanted = true;
    void connect();
  },
  stop: () => {
    const connection = state.connection;
    clearTimeout(state.timer);
    Object.assign(state, { connection: null, isWanted: false, hasConnected: false, attempt: 0, timer: undefined });
    realtimeStatusStore.set('offline');
    void connection?.stop().catch(() => undefined);
  },
};
