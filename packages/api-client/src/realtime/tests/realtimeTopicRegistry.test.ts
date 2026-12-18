import assert from 'node:assert/strict';
import { test } from 'node:test';
import { realtimeTopicRegistry } from '../realtimeTopicRegistry.ts';

const envelope = (topic: string) => ({ topic, payload: { id: 'n-1' }, occurredOn: '2026-12-19T00:00:00Z' });

test('runs every handler of the topic and only that topic', () => {
  const received: string[] = [];
  const stop = realtimeTopicRegistry.subscribe('notification.created', (message) => received.push(`a:${message.topic}`));
  realtimeTopicRegistry.subscribe('chat.message_sent', (message) => received.push(`b:${message.topic}`));
  realtimeTopicRegistry.dispatch(envelope('notification.created'));
  stop();
  assert.deepEqual(received, ['a:notification.created']);
});

test('stops calling a handler after it unsubscribes', () => {
  const received: string[] = [];
  const stop = realtimeTopicRegistry.subscribe('notification.unread_changed', (message) => received.push(message.topic));
  stop();
  realtimeTopicRegistry.dispatch(envelope('notification.unread_changed'));
  assert.deepEqual(received, []);
});

test('keeps calling other handlers when one throws', () => {
  const received: string[] = [];
  realtimeTopicRegistry.subscribe('realtime.reconnected', () => { throw new Error('screen failed'); });
  realtimeTopicRegistry.subscribe('realtime.reconnected', (message) => received.push(message.topic));
  realtimeTopicRegistry.dispatch(envelope('realtime.reconnected'));
  assert.deepEqual(received, ['realtime.reconnected']);
});
