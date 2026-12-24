export const matchmakerActionCopy: Readonly<Record<string, { label: string; note: string; needsReason: boolean }>> = {
  Pause: { label: 'Pause', note: 'Current members stay. No new members can choose this matchmaker.', needsReason: true },
  Resume: { label: 'Take new members again', note: 'Members can choose this matchmaker again.', needsReason: false },
  Archive: { label: 'Archive', note: 'For someone who left. They must not look after any member.', needsReason: true },
};
