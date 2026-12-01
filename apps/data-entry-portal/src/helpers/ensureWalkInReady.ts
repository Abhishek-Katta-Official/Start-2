import type { WalkInForm } from '../types/forms/WalkInForm';

export function ensureWalkInReady(values: WalkInForm) {
  const missing = [['phone', values.phoneNumber], ['first name', values.firstName], ['branch', values.branchId], ['matchmaker', values.matchmakerId]].filter(([, value]) => !value.trim()).map(([name]) => name);
  if (missing.length > 0) throw new Error(`Enter the ${missing.join(', ')}.`);
  if (values.consent !== 'Yes') throw new Error('Record the client’s consent before registering.');
}
