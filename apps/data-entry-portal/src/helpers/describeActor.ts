import type { ActorContext } from '../types/ActorContext';

export const describeActor = (changedBy: string, subjectUserId: string, context: ActorContext) =>
  changedBy === context.myUserId ? 'You' : changedBy === subjectUserId ? 'Member' : context.staffNames.get(changedBy) ?? 'Staff';
