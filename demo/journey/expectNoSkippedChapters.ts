import { expect, test } from '@playwright/test';

export function expectNoSkippedChapters() {
  const skipped = test.info().annotations.filter((annotation) => annotation.type === 'demo step skipped').map((annotation) => annotation.description);
  expect(skipped, 'every chapter of the demo ran').toEqual([]);
}
