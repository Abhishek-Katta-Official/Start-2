import type { ConsentRecordStatus } from './ConsentRecordStatus';

export interface ConsentRecord {
  id: string;
  purposeCode: string;
  channel: string;
  status: ConsentRecordStatus;
  textVersion: number;
  capturedOn: string;
  expiresOn: string | null;
  withdrawnOn: string | null;
}
