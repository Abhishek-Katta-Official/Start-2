import type { StatusTone } from '../types/StatusTone';

const successWords = ['active', 'approved', 'done', 'scheduled', 'published', 'saved', 'verified', 'paid', 'recorded', 'connected', 'accepted', 'on'];
const dangerWords = ['overdue', 'rejected', 'disabled', 'flagged', 'failed', 'suspended', 'deactivated', 'declined', 'off'];
const infoWords = ['reverted', 'draft', 'invited', 'married'];

export function toneOfStatus(status: string): StatusTone {
  const value = status.toLowerCase();
  return successWords.includes(value) ? 'success' : dangerWords.includes(value) ? 'danger' : infoWords.includes(value) ? 'info' : 'warning';
}
