import { useState } from 'react';
import { branchDeskApi } from '@matrimony/api-client';
import { branchActionCopy } from '../constants/branchActionCopy';
import { toNoteOrNull } from '../helpers/toNoteOrNull';
import type { BranchSectionProps } from '../types/BranchSectionProps';
import { useBranchChange } from './useBranchChange';

export function useBranchStatus({ detail, onSaved }: BranchSectionProps) {
  const options = detail.allowedActions.map((action) => branchActionCopy[action]);
  const [label, choose] = useState('');
  const [reason, setReason] = useState('');
  const change = useBranchChange({ detail, onSaved });
  const chosen = options.find((option) => option.label === label) ?? options[0];
  return { options, chosen, choose, reason, setReason, change, isReady: !change.isPending && (!chosen.needsReason || reason.trim().length >= 5), apply: () => change.mutate(() => branchDeskApi.changeStatus(detail.branch.id, chosen.action, toNoteOrNull(reason), detail.branch.revision)) };
}
