import type { MemberAccount } from './MemberAccount';

export interface MergePreview {
  source: MemberAccount;
  target: MemberAccount;
  linkedUsers: number;
  tenantAssociations: number;
  tags: number;
  accessGrants: number;
  consents: number;
  relationships: number;
  canMerge: boolean;
  notes: string[];
}
