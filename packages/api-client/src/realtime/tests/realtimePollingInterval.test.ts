import assert from 'node:assert/strict';
import { test } from 'node:test';
import { realtimePollingInterval } from '../realtimePollingInterval.ts';

test('polls at the given interval while offline or connecting', () => {
  assert.deepEqual([realtimePollingInterval('offline', 10_000), realtimePollingInterval('connecting', 10_000)], [10_000, 10_000]);
});

test('stops polling once connected', () => {
  assert.equal(realtimePollingInterval('connected', 10_000), false);
});
