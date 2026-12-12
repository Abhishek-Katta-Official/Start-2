import type { InterestAction } from '@matrimony/api-client';

const actionsWithSheet: readonly InterestAction[] = ['decline', 'request-information', 'respond-information'];

export const needsInterestSheet = (action: InterestAction): boolean => actionsWithSheet.includes(action);
