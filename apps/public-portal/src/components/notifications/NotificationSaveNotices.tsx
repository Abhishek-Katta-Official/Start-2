import { Notice, describeError } from '@matrimony/ui';
import type { NotificationSaveNoticesProps } from '../../types/NotificationSaveNoticesProps';

export function NotificationSaveNotices({ isSaved, isConflict, error }: NotificationSaveNoticesProps) {
  return isConflict ? (
    <Notice tone="warning" title="These settings changed in another window. We loaded the latest." message="Check them and save again if you still want to change them." />
  ) : error ? (
    <Notice tone="danger" title="Your notification settings were not saved" message={describeError(error) ?? undefined} />
  ) : isSaved ? (
    <Notice tone="success" title="Notification settings saved" />
  ) : null;
}
