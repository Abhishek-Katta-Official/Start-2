import { ActivityIndicator, Image, Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import { useProtectedFile } from '../../../hooks/useProtectedFile';
import type { GalleryThumbnailProps } from '../../../types/GalleryThumbnailProps';

export function GalleryThumbnail({ photo, size, label, onPress }: GalleryThumbnailProps) {
  const file = useProtectedFile(photo.contentPath);
  return (
    <Pressable accessibilityRole="imagebutton" accessibilityLabel={label} onPress={onPress} style={({ pressed }) => [styles.frame, { width: size, height: size }, pressed && styles.pressed]}>
      {file.data ? <Image source={{ uri: file.data }} style={styles.image} resizeMode="cover" /> : <View style={styles.placeholder}><ActivityIndicator color={colors.gold} /></View>}
      {photo.isPrimary && (
        <View style={styles.badge}>
          <Text style={styles.badgeText}>Primary</Text>
        </View>
      )}
    </Pressable>
  );
}

const styles = StyleSheet.create({
  frame: { borderRadius: radius.sm, borderWidth: 1.5, borderColor: colors.gold, padding: 3, backgroundColor: colors.surface, overflow: 'hidden', ...shadows.card },
  pressed: { opacity: 0.85 },
  image: { width: '100%', height: '100%', borderRadius: radius.sm - 1 },
  placeholder: { flex: 1, alignItems: 'center', justifyContent: 'center', backgroundColor: colors.surfaceMuted },
  badge: { position: 'absolute', left: spacing.xs, bottom: spacing.xs, backgroundColor: colors.primaryDark, borderRadius: radius.sm, paddingHorizontal: spacing.xs, paddingVertical: 2 },
  badgeText: { ...typography.overline, color: colors.gold },
});
