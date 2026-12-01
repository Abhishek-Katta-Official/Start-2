import type { CurationMember } from './CurationMember';

export interface MemberPickerProps {
  members: CurationMember[];
  selectedUserId: string | null;
  onSelect: (userId: string) => void;
}
