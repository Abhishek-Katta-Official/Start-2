import type { UserSummary } from '@matrimony/api-client';

export const describeUser = (user: UserSummary) => user.displayName ?? user.email ?? user.phoneNumber ?? user.publicId.slice(0, 8);

export const formatMoment = (iso: string | null) => (iso ? new Date(iso).toLocaleString() : 'Never');
