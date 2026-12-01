import { useMemo, useState } from 'react';
import { editorTabs } from '../constants/editorTabs';
import { mapEditorValues } from '../mappers/editorValuesMapper';
import { useEditorForm } from './useEditorForm';
import { useMemberRecord } from './useMemberRecord';
import { useSaveMember } from './useSaveMember';

export function useMemberEditor(userId: string) {
  const record = useMemberRecord(userId);
  const original = useMemo(() => mapEditorValues({ account: record.account.data, profile: record.profile.data, preferences: record.preferences.data }), [record.account.data, record.profile.data, record.preferences.data]);
  const form = useEditorForm(original);
  const saving = useSaveMember(userId, original, form.values);
  const [tab, setTab] = useState(editorTabs[0].name);
  return { record, original, form, saving, tab, setTab };
}
