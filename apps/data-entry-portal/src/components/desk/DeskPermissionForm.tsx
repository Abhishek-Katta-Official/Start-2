import { MatchmakerActionChoices, MatchmakerDaysField, Notice, PremiumButton, SelectField, TextField } from '@matrimony/ui';
import { permissionMethodOptions } from '../../constants/permissionMethodOptions';
import { useDeskPermissionForm } from '../../hooks/useDeskPermissionForm';
import type { DeskSectionProps } from '../../types/DeskSectionProps';

export function DeskPermissionForm({ detail, changes }: DeskSectionProps) {
  const form = useDeskPermissionForm(detail);
  const isIncomplete = form.actions.length === 0 || form.note.trim().length < 5;
  return (
    <>
      <Notice tone="info" title="Record only what the member told you" message="The member is notified and sees that you recorded it." />
      <MatchmakerActionChoices actions={detail.actions} selected={form.actions} onChange={form.setActions} />
      <MatchmakerDaysField options={detail.dayOptions} days={form.days} onChange={form.setDays} />
      <SelectField label="How they told you" options={permissionMethodOptions.map((option) => option.title)} selected={[form.methodTitle]} onChange={([title]) => form.setMethodTitle(title ?? form.methodTitle)} isRequired />
      <TextField label="Note" value={form.note} onChangeText={form.setNote} hint="Who you spoke to and when. At least 5 characters." multiline maxLength={500} isRequired />
      <PremiumButton label="Record permission" variant="gold" isDisabled={changes.isBusy || isIncomplete} onPress={() => changes.recordPermission({ actions: form.actions, days: form.days, method: form.method, note: form.note.trim() })} />
    </>
  );
}
