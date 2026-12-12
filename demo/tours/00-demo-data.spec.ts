import { test } from '@playwright/test';
import { seedDemoData } from '../data/seedDemoData';

test('Demo data: brokers and published members', async () => {
  const lines: string[] = [];
  await seedDemoData((line) => lines.push(line));
  test.info().annotations.push(...lines.map((description) => ({ type: 'demo data', description })));
  console.log(lines.join('\n'));
});
