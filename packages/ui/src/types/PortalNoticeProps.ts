import type { PortalUiSettings } from '@matrimony/api-client';

export interface PortalNoticeProps {
  settings: Partial<PortalUiSettings> | null;
}
