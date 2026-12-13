import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { describeError } from '../../formatting/describeError';
import { useProfilePreview } from '../../hooks/useProfilePreview';
import type { ProfilePanelProps } from '../../types/ProfilePanelProps';
import { Notice } from '../feedback/Notice';
import { ProfileViewCard } from './ProfileViewCard';

export function ProfilePreviewPanel({ management }: ProfilePanelProps) {
  const preview = useProfilePreview(management);
  return preview.data ? (
    <>
      <Notice tone="info" title="How other members see this profile" message="Private fields such as date of birth, employer, exact income and contact details are never shown." />
      <ProfileViewCard view={preview.data} />
    </>
  ) : preview.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : (
    <Notice tone="danger" title={describeError(preview.error) ?? 'The preview could not be loaded.'} />
  );
}
