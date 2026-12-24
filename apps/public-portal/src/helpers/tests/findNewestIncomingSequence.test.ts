import assert from 'node:assert/strict';
import { test } from 'node:test';
import type { ChatMessage } from '@matrimony/api-client';
import { findNewestIncomingSequence } from '../findNewestIncomingSequence.ts';

const toMessage = (sequence: number, isMine: boolean) => ({ sequence, isMine }) as ChatMessage;

test('finds the newest message from the other member after the thread was opened', () => {
  assert.equal(findNewestIncomingSequence([toMessage(1, false), toMessage(2, false), toMessage(3, false), toMessage(4, true)], 1), 3);
});

test('ignores my own messages and the messages that were already there', () => {
  assert.equal(findNewestIncomingSequence([toMessage(1, false), toMessage(2, true)], 1), null);
});
