import assert from 'node:assert/strict';
import { test } from 'node:test';
import type { ChatMessage, ChatMessagePage } from '@matrimony/api-client';
import { mergeMessagesBySequence } from '../mergeMessagesBySequence.ts';

const toMessage = (sequence: number, text = `message ${sequence}`) => ({ id: `m${sequence}`, sequence, text }) as ChatMessage;
const toPage = (sequences: number[], lastSequence = sequences.at(-1) ?? 0): ChatMessagePage => ({ messages: sequences.map((sequence) => toMessage(sequence)), olderCursor: null, lastSequence });
const readSequences = (page: ChatMessagePage) => page.messages.map((message) => message.sequence);

test('takes the first page as it is', () => {
  assert.deepEqual(readSequences(mergeMessagesBySequence(undefined, toPage([1, 2]))), [1, 2]);
});

test('appends the missed messages in order without duplicates', () => {
  const merged = mergeMessagesBySequence(toPage([1, 2, 3]), toPage([3, 4, 5, 6]));
  assert.deepEqual([readSequences(merged), merged.lastSequence], [[1, 2, 3, 4, 5, 6], 6]);
});

test('sorts messages that arrive out of order', () => {
  assert.deepEqual(readSequences(mergeMessagesBySequence(toPage([3, 4]), toPage([1, 2]))), [1, 2, 3, 4]);
});

test('keeps newer messages when an older response arrives late', () => {
  const merged = mergeMessagesBySequence(toPage([1, 2, 3]), toPage([1, 2]));
  assert.deepEqual([readSequences(merged), merged.lastSequence], [[1, 2, 3], 3]);
});

test('takes the incoming copy of a message that was edited or deleted', () => {
  const revised = { ...toPage([1, 2]), messages: [toMessage(2, 'edited')] };
  assert.deepEqual(mergeMessagesBySequence(toPage([1, 2]), revised).messages.map((message) => message.text), ['message 1', 'edited']);
});

test('starts again from the incoming page when there is a gap', () => {
  assert.deepEqual(readSequences(mergeMessagesBySequence(toPage([1, 2]), toPage([50, 51]))), [50, 51]);
});

test('keeps the held messages when nothing new arrived', () => {
  assert.deepEqual(readSequences(mergeMessagesBySequence(toPage([1, 2]), toPage([], 2))), [1, 2]);
});
