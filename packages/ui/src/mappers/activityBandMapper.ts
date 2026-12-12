export const activityBandLabels = { ActiveThisWeek: 'Active this week', ActiveThisMonth: 'Active this month' } as const;

export const mapActivityBandLabel = (band: keyof typeof activityBandLabels) => activityBandLabels[band];
