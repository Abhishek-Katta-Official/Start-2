import type { useMembershipSearch } from '../hooks/useMembershipSearch';

export interface MembershipFiltersProps {
  search: ReturnType<typeof useMembershipSearch>;
}
