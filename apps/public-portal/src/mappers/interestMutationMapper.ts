import { interestsApi, type InterestDeclineReason } from '@matrimony/api-client';
import type { InterestActionInput } from '../types/InterestActionInput';

export const mapInterestMutation = ({ interestId, action, request }: InterestActionInput, memberUserId: string | null = null) =>
  action === 'decline'
    ? interestsApi.decline(interestId, { reasonCode: (request?.reasonCode as InterestDeclineReason | null | undefined) ?? null, message: request?.message ?? null }, memberUserId)
    : interestsApi.act(interestId, action, request ?? {}, memberUserId);
