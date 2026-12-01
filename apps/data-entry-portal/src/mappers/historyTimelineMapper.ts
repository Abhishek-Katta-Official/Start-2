import type { FieldChange } from '@matrimony/api-client';
import type { TimelineItem } from '@matrimony/ui';
import { describeActor } from '../helpers/describeActor';
import { describeFieldLabel } from '../helpers/describeFieldLabel';
import { describeValue } from '../helpers/describeValue';
import { formatWhen } from '../helpers/formatWhen';
import { toFormKey } from '../helpers/toFormKey';
import type { ActorContext } from '../types/ActorContext';

export const mapTimelineItem = (change: FieldChange, context: ActorContext): TimelineItem => ({
  key: change.id,
  title: `${describeFieldLabel(toFormKey(change))} ${change.status === 'Reverted' ? 'change reverted' : 'changed'}`,
  detail: `${describeValue(change.oldValue)} → ${describeValue(change.newValue)}`,
  meta: `${describeActor(change.changedBy, change.subjectUserId, context)} · ${formatWhen(change.changedOn)}`,
});

export const mapTimeline = (changes: FieldChange[] | undefined, context: ActorContext, take = 12) =>
  (changes ?? []).slice(0, take).map((change) => mapTimelineItem(change, context));
