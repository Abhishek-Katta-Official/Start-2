import { ActionRow, FormCard, Notice, describeError } from '@matrimony/ui';
import { useShortlistReminders } from '../../hooks/useShortlistReminders';
import { describeReminder } from '../../mappers/shortlistMapper';

export function UpcomingReminders() {
  const { reminders, complete, dismiss, error } = useShortlistReminders();
  return (
    <FormCard title="Upcoming reminders" subtitle="Reminders you set on shortlisted profiles. You get an in-app notification when one is due.">
      {error && <Notice tone="danger" title={describeError(error) ?? ''} />}
      {reminders.data?.length === 0 && <Notice tone="info" title="No open reminders" />}
      {reminders.data?.map((reminder) => (
        <FormCard key={reminder.id} title={reminder.title} subtitle={describeReminder(reminder)}>
          <ActionRow
            actions={[
              { label: 'Done', onPress: () => complete.mutate(reminder.id) },
              { label: 'Dismiss', onPress: () => dismiss.mutate(reminder.id), variant: 'ghost' },
            ]}
          />
        </FormCard>
      ))}
    </FormCard>
  );
}
