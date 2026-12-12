import { membersApi, subscriptionsApi, type Branch, type Matchmaker } from '@matrimony/api-client';
import type { BureauSubscriptionResult } from '../types/BureauSubscriptionResult';

export async function subscribeToBureau(branch: Branch, matchmaker: Matchmaker): Promise<BureauSubscriptionResult> {
  const checkout = await subscriptionsApi.subscribe('BUREAU_SERVICE', branch.id, matchmaker.id);
  return { checkout, member: await membersApi.assignBureau(branch.id, matchmaker.id) };
}
