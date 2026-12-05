import { ActionRow, ChoiceChips, FormCard, Notice, PremiumButton, TextField, describeError } from '@matrimony/ui';
import { shortlistOptions } from '../../constants/shortlistOptions';
import { useScheduleReminder } from '../../hooks/useScheduleReminder';
import { useShortlistNotes } from '../../hooks/useShortlistNotes';
import type { ShortlistItemDetailsProps } from '../../types/ShortlistItemDetailsProps';

export function ShortlistItemDetails({ itemId }: ShortlistItemDetailsProps) {
  const notes = useShortlistNotes(itemId);
  const { form, schedule } = useScheduleReminder(itemId);
  return (
    <>
      <FormCard title="Private notes" subtitle="Only you can read these notes. The candidate is never told.">
        {(notes.error ?? schedule.error) && <Notice tone="danger" title={describeError(notes.error ?? schedule.error) ?? ''} />}
        {notes.notes.data?.map((note) => (
          <FormCard key={note.id} title={note.text} subtitle={new Date(note.editedOn ?? note.writtenOn).toLocaleString()}>
            <ActionRow actions={[{ label: 'Delete note', onPress: () => notes.remove.mutate(note.id), variant: 'ghost' }]} />
          </FormCard>
        ))}
        <TextField label="Add a note" value={notes.draft} onChangeText={notes.setDraft} multiline maxLength={1000} />
        <PremiumButton label="Save note" variant="secondary" onPress={() => notes.create.mutate()} />
      </FormCard>
      <FormCard title="Set a reminder" subtitle="Date and time in your time zone, for example 2027-01-15 18:30.">
        <TextField label="Title" value={form.values.title} onChangeText={form.bind('title')} maxLength={120} isRequired />
        <TextField label="Remind on" value={form.values.remindOn} onChangeText={form.bind('remindOn')} placeholder="YYYY-MM-DD HH:mm" isRequired />
        <ChoiceChips label="Type" options={shortlistOptions.reminderTypes} selected={form.values.reminderType} onChange={form.bind('reminderType')} />
        <PremiumButton label="Schedule reminder" variant="secondary" onPress={() => schedule.mutate()} />
        {schedule.isSuccess && <Notice tone="success" title="Reminder scheduled" />}
      </FormCard>
    </>
  );
}
