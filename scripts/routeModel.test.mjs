import { test } from 'node:test';
import assert from 'node:assert/strict';
import { routeModel } from './routeModel.mjs';

test('mechanical work without risk goes to the lightest model', () => {
  const route = routeModel({ text: 'Regenerate the backlog markdown and update the tracker' });
  assert.equal(route.model, 'haiku');
  assert.equal(route.effort, 'low');
});

test('security work is raised to opus high even from a light agent', () => {
  const route = routeModel({ text: 'Fix the permission escalation in role assignment', agent: 'Explore' });
  assert.equal(route.model, 'opus');
  assert.equal(route.effort, 'high');
});

test('mechanical words do not lower a task that is also high risk', () => {
  const route = routeModel({ text: 'Rename the refund webhook signature check', agent: 'payment-brick' });
  assert.equal(route.model, 'opus');
});

test('ordinary brick feature work uses sonnet', () => {
  const route = routeModel({ text: 'Implement the shortlist compare screen and its hook', agent: 'shortlist-brick' });
  assert.equal(route.model, 'sonnet');
  assert.equal(route.effort, 'high');
});

test('work across many bricks gets more effort', () => {
  const route = routeModel({ text: 'Implement a summary of profile, search and interest and chat activity' });
  assert.equal(route.effort, 'high');
});

test('the top tier is used only on repeated failure of high-risk work', () => {
  assert.equal(routeModel({ text: 'Implement the shortlist screen', agent: 'shortlist-brick', attempt: 4 }).model, 'opus');
  assert.equal(routeModel({ text: 'Root cause the payment race', agent: 'payment-brick', attempt: 3 }).model, 'fable');
});

test('effort never goes above the automatic ceiling', () => {
  const route = routeModel({ text: `security migration ${'x'.repeat(2000)} identity member profile search`, attempt: 3 });
  assert.equal(route.effort, 'xhigh');
});

test('unknown agents use the fallback', () => {
  const route = routeModel({ text: '', agent: 'someone-new' });
  assert.deepEqual([route.model, route.effort], ['sonnet', 'medium']);
});
