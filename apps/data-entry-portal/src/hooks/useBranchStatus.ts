import { useState } from 'react';
import { branchDeskApi, type BranchDeskDetail } from '@matrimony/api-client';
import { branchActionCopy } from '../constants/branchActionCopy';
import { toNoteOrNull } from '../helpers/toNoteOrNull';
import { useBranchChange } from './useBranchChange';

export function useBranchStatus({ allowedActions, branch }: BranchDeskDetail) {
  const options = allowedActions.map((action) => branchActionCopy[action]);
  const [label, choose] = useState(options[0].label);
  const [reason, setReason] = useState('');
  const change = useBranchChange(branch.id);
  const chosen = options.find((option) => option.label === label) ?? options[0];
  return { options, chosen, choose, reason, setReason, change, isReady: !change.isPending && (!chosen.needsReason || reason.trim().length >= 5), apply: () => change.mutate(() => branchDeskApi.changeStatus(branch.id, chosen.action, toNoteOrNull(reason), branch.revision)) };
}
