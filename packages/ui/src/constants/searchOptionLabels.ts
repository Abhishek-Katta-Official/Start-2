import { verifiedDetailLabels } from './verifiedDetailLabels';

export const searchOptionLabels: Record<string, Record<string, string>> = {
  ACTIVITY_LAST_ACTIVE: { '7': 'This week', '30': 'This month', '90': 'Last 3 months' },
  VERIFIED_DETAILS: verifiedDetailLabels,
};
