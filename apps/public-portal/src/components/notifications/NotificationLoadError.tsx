import { ActionRow, Notice } from '@matrimony/ui';
import type { NotificationLoadErrorProps } from '../../types/NotificationLoadErrorProps';

export function NotificationLoadError({ title, onRetry }: NotificationLoadErrorProps) {
  return (
    <>
      <Notice tone="danger" title={title} />
      <ActionRow actions={[{ label: 'Try again', onPress: onRetry, variant: 'secondary' }]} />
    </>
  );
}
