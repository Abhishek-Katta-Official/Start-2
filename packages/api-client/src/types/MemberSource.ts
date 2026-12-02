export interface MemberSource {
  id: string;
  code: string;
  name: string;
  description: string | null;
  isSystemDefined: boolean;
  isActive: boolean;
  displayOrder: number;
}
