import type { DevelopmentCodeNoticeProps } from '../../types/DevelopmentCodeNoticeProps';
import { Notice } from './Notice';

export function DevelopmentCodeNotice({ code }: DevelopmentCodeNoticeProps) {
  return code ? <Notice tone="info" title={`Development code: ${code}`} message="Shown only in Development because no SMS or email provider is configured yet." /> : null;
}
