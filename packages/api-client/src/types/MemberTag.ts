export interface MemberTag {
  id: string;
  code: string;
  name: string;
  description: string | null;
  category: string;
  isSystemDefined: boolean;
  isActive: boolean;
}
