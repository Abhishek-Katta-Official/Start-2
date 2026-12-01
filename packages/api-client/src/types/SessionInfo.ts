export interface SessionInfo {
  id: string;
  deviceName: string | null;
  deviceType: string;
  ipAddress: string | null;
  userAgent: string | null;
  startedOn: string;
  lastActivityOn: string;
  expiresOn: string;
  revokedOn: string | null;
  status: 'Active' | 'Revoked' | 'Expired';
  isCurrent: boolean;
}
