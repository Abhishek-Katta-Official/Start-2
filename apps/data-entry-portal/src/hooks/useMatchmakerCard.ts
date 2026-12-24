import { useState } from 'react';
import { matchmakerRecordsApi } from '@matrimony/api-client';
import { useFormState } from '@matrimony/ui';
import { mapMatchmakerDetails, mapMatchmakerForm } from '../mappers/matchmakerFormMapper';
import { toNoteOrNull } from '../helpers/toNoteOrNull';
import type { MatchmakerRecordCardProps } from '../types/MatchmakerRecordCardProps';

export function useMatchmakerCard({ record, records }: MatchmakerRecordCardProps) {
  const [mode, setMode] = useState<string | null>(null);
  const [reason, setReason] = useState('');
  const form = useFormState(mapMatchmakerForm(record));
  const close = () => setMode(null);
  const save = () => records.change.mutate(() => matchmakerRecordsApi.update(record.id, { ...mapMatchmakerDetails(form.values), expectedRevision: record.revision }), { onSuccess: close });
  return { mode, open: setMode, close, reason, setReason, form, save, apply: (action: string) => records.change.mutate(() => matchmakerRecordsApi.changeStatus(record.id, action, toNoteOrNull(reason), record.revision), { onSuccess: close }) };
}
