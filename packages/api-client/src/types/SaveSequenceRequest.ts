export interface SaveSequenceRequest {
  tenantId: string | null;
  branchId: string | null;
  prefix: string;
  numberLength: number;
  resetPeriod: string;
  isActive: boolean;
}
