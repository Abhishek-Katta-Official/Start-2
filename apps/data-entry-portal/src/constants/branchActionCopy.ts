import type { BranchActionCopy } from '../types/BranchActionCopy';

export const branchActionCopy: Readonly<Record<string, BranchActionCopy>> = {
  Activate: { action: 'activate', label: 'Open branch', needsReason: false, note: 'Members can find this branch and choose it.' },
  Suspend: { action: 'suspend', label: 'Pause branch', needsReason: true, note: 'Members can no longer choose this branch. The members who are already here stay.' },
  Close: { action: 'close', label: 'Close for good', needsReason: true, note: 'A closed branch can never open again. Move its members, matchmakers and staff first.' },
};
