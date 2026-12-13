import { ProfileViewCard } from '@matrimony/ui';
import { useEngagement } from '../../hooks/useEngagement';
import type { ProfileViewContentProps } from '../../types/ProfileViewContentProps';
import { EngagementButtons } from '../engagement/EngagementButtons';
import { EngagementPanel } from '../engagement/EngagementPanel';

export function ProfileViewContent({ view }: ProfileViewContentProps) {
  const engagement = useEngagement(view.ownerUserId);
  return (
    <>
      <ProfileViewCard view={view} actions={<EngagementButtons engagement={engagement} personName={view.displayName} />} />
      <EngagementPanel engagement={engagement} />
    </>
  );
}
