import type { InterestAction } from '@matrimony/api-client';

const actionsWithSheet: readonly InterestAction[] = ['decline'];

export const needsInterestSheet = (action: InterestAction): boolean => actionsWithSheet.includes(action);
