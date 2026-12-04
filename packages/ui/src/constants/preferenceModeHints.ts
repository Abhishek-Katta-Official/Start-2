export const preferenceModeHints: Record<string, string> = {
  MustHave: 'Candidates outside this condition are excluded.',
  Preferred: 'Candidates who match may get a higher score.',
  Acceptable: 'Acceptable without raising the score.',
  Excluded: 'Candidates who match this are excluded.',
  Informational: 'Saved for reference only; not used for matching.',
};
