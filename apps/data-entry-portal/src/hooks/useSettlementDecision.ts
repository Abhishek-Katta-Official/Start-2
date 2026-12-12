import { useState } from 'react';
import { settlementDecisions } from '../constants/settlementDecisions';
import { toNoteOrNull } from '../helpers/toNoteOrNull';
import { usePaymentMutation } from './usePaymentMutation';

export function useSettlementDecision(kind: 'refund' | 'offline', settlementId: string, onDone: () => void) {
  const [note, changeNote] = useState('');
  const approve = usePaymentMutation(() => settlementDecisions[kind].approve(settlementId, toNoteOrNull(note)), onDone);
  const reject = usePaymentMutation(() => settlementDecisions[kind].reject(settlementId, toNoteOrNull(note)), onDone);
  return { note, changeNote, approve, reject, error: approve.error ?? reject.error };
}
