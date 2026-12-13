import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import type { ProfilePhotoCardProps } from '../../types/ProfilePhotoCardProps';
import { FieldLabel } from '../inputs/FieldLabel';
import { FormCard } from '../layout/FormCard';
import { Notice } from '../feedback/Notice';
import { PremiumButton } from '../actions/PremiumButton';
import { StatusBadge } from '../feedback/StatusBadge';
import { ProfilePortrait } from './view/ProfilePortrait';

const tones = { Approved: 'verified', Pending: 'pending', Rejected: 'rejected' } as const;

export function ProfilePhotoCard({ photos, initials }: ProfilePhotoCardProps) {
  const primary = photos.primary;
  return (
    <FormCard title="Profile photo" subtitle="A clear, recent photo of your face. It is required before your profile can be submitted.">
      <View style={styles.row}>
        <ProfilePortrait photo={primary} initials={initials} size={160} />
        <View style={styles.details}>
          <FieldLabel label="Primary photo" isRequired />
          {primary ? <StatusBadge label={primary.approvalStatus} tone={tones[primary.approvalStatus]} /> : <Text style={styles.hint}>No photo yet.</Text>}
          {primary?.rejectionReason && <Text style={styles.rejected}>{primary.rejectionReason}</Text>}
          <PremiumButton label={primary ? 'Replace profile photo' : 'Upload profile photo'} variant="gold" onPress={photos.uploadProfilePhoto} />
        </View>
      </View>
      {!primary && <Notice tone="warning" title="Profile photo required" message="Upload a JPG, PNG or WebP photo up to 5 MB to continue." />}
    </FormCard>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', flexWrap: 'wrap', alignItems: 'center', gap: spacing.lg },
  details: { flex: 1, minWidth: 200, gap: spacing.sm },
  hint: { ...typography.body, color: colors.mutedText },
  rejected: { ...typography.body, color: colors.danger },
});
