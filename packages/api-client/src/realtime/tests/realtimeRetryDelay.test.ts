import assert from 'node:assert/strict';
import { test } from 'node:test';
import { realtimeRetryDelay } from '../realtimeRetryDelay.ts';

const schedule = [
  { retryCount: 0, base: 0, cap: 1_000 },
  { retryCount: 1, base: 2_000, cap: 1_000 },
  { retryCount: 2, base: 5_000, cap: 1_000 },
  { retryCount: 3, base: 10_000, cap: 2_000 },
  { retryCount: 4, base: 30_000, cap: 6_000 },
  { retryCount: 25, base: 30_000, cap: 6_000 },
];

test('waits the scheduled delay when the jitter is zero', () => {
  assert.deepEqual(schedule.map((step) => realtimeRetryDelay(step.retryCount, () => 0)), schedule.map((step) => step.base));
});

test('adds at most the jitter cap on top of each scheduled delay', () => {
  assert.deepEqual(schedule.map((step) => realtimeRetryDelay(step.retryCount, () => 1)), schedule.map((step) => step.base + step.cap));
});

test('keeps random delays inside the window', () => {
  const delays = schedule.map((step) => ({ step, delay: realtimeRetryDelay(step.retryCount) }));
  assert.ok(delays.every(({ step, delay }) => delay >= step.base && delay <= step.base + step.cap));
});
