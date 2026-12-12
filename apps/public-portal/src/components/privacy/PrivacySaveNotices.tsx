import { Notice, describeError } from '@matrimony/ui';
import type { PrivacySaveNoticesProps } from '../../types/PrivacySaveNoticesProps';

export function PrivacySaveNotices({ isSaved, isConflict, error }: PrivacySaveNoticesProps) {
  return isConflict ? (
    <Notice tone="warning" title="These settings changed on another device. We loaded the latest." message="Check them and save again if you still want to change them." />
  ) : error ? (
    <Notice tone="danger" title="Your privacy settings were not saved" message={describeError(error) ?? undefined} />
  ) : isSaved ? (
    <Notice tone="success" title="Privacy settings saved" />
  ) : null;
}
