export interface MemberNumberSequence {
  id: string;
  tenantId: string | null;
  branchId: string | null;
  prefix: string;
  currentValue: number;
  numberLength: number;
  resetPeriod: string;
  lastResetOn: string | null;
  isActive: boolean;
  nextNumberExample: string;
}
