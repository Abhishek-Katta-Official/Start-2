import type { FieldChange } from '@matrimony/api-client';

const lowerFirst = (value: string) => value.charAt(0).toLowerCase() + value.slice(1);

const sourceOfArea: Record<string, string> = { MemberAccount: 'account', PartnerPreference: 'preferences', MemberProfile: 'profile' };

export function toFormKey(change: FieldChange): string {
  const parts = change.field.split('.').map(lowerFirst);
  const source = sourceOfArea[change.area] ?? lowerFirst(change.area);
  return source === 'profile' && parts.length > 1 ? `${parts[0]}.${parts[parts.length - 1]}` : `${source}.${parts[parts.length - 1]}`;
}
