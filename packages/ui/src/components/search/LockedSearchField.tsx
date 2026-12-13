import type { LockedSearchFieldProps } from '../../types/LockedSearchFieldProps';
import { Notice } from '../feedback/Notice';

export function LockedSearchField({ field }: LockedSearchFieldProps) {
  return <Notice tone="info" title={`${field.label}: ${(field.lockedValues ?? []).join(', ')} (read-only)`} message="Based on your profile." />;
}
