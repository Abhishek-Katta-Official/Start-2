export interface TenantLifecycleRequest {
  reason: string | null;
  expectedVersion: string | null;
  confirmExportAndRetention?: boolean;
}
