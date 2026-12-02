import type { ProfilePanelProps } from '../../types/ProfilePanelProps';
import { ProfileDocumentsPanel } from './ProfileDocumentsPanel';
import { ProfileEducationPanel } from './ProfileEducationPanel';
import { ProfileOverviewPanel } from './ProfileOverviewPanel';
import { ProfilePhotosPanel } from './ProfilePhotosPanel';
import { ProfilePreviewPanel } from './ProfilePreviewPanel';
import { ProfileVersionsPanel } from './ProfileVersionsPanel';

export function ProfileTabContent(props: ProfilePanelProps) {
  const tab = props.management.tab;
  return tab === 'Education' ? (
    <ProfileEducationPanel {...props} />
  ) : tab === 'Photos' ? (
    <ProfilePhotosPanel {...props} />
  ) : tab === 'Documents' ? (
    <ProfileDocumentsPanel {...props} />
  ) : tab === 'Versions' ? (
    <ProfileVersionsPanel {...props} />
  ) : tab === 'Preview' ? (
    <ProfilePreviewPanel {...props} />
  ) : (
    <ProfileOverviewPanel {...props} />
  );
}
