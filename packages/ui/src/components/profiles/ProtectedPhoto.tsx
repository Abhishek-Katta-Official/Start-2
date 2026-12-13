import { ActivityIndicator, Image, Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import { useProtectedFile } from '../../hooks/useProtectedFile';
import type { ProtectedPhotoProps } from '../../types/ProtectedPhotoProps';
import { StatusBadge } from '../feedback/StatusBadge';

const tones = { Approved: 'verified', Pending: 'pending', Rejected: 'rejected' } as const;

export function ProtectedPhoto({ photo, isSelected = false, onPress }: ProtectedPhotoProps) {
  const file = useProtectedFile(photo.contentPath);
  return (
    <Pressable onPress={onPress} accessibilityRole="button" accessibilityLabel={`Photo ${photo.fileName}`} style={[styles.card, isSelected && styles.selected]}>
      {file.data ? <Image source={{ uri: file.data }} style={styles.image} resizeMode="cover" /> : <View style={styles.image}><ActivityIndicator color={colors.primary} /></View>}
      <View style={styles.meta}>
        <StatusBadge label={photo.approvalStatus} tone={tones[photo.approvalStatus]} />
        <Text style={styles.caption}>{photo.isPrimary ? 'Primary · ' : ''}{photo.visibility}</Text>
      </View>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  card: { width: 160, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, overflow: 'hidden', backgroundColor: colors.surface },
  selected: { borderColor: colors.primary, borderWidth: 2 },
  image: { width: '100%', height: 160, alignItems: 'center', justifyContent: 'center', backgroundColor: colors.surfaceMuted },
  meta: { padding: spacing.sm, gap: spacing.xs },
  caption: { ...typography.caption, color: colors.mutedText },
});
