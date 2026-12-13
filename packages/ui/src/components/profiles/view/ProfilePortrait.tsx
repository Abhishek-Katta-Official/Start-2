import { ActivityIndicator, Image, StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, typography } from '@matrimony/config';
import { useProtectedFile } from '../../../hooks/useProtectedFile';
import type { ProfilePortraitProps } from '../../../types/ProfilePortraitProps';

export function ProfilePortrait({ photo, initials, size }: ProfilePortraitProps) {
  const file = useProtectedFile(photo?.contentPath ?? '');
  const frame = { width: size, height: Math.round(size * 1.25) };
  return (
    <View style={[styles.outer, frame]}>
      <View style={styles.inner}>
        {photo && file.data ? (
          <Image source={{ uri: file.data }} accessibilityLabel="Profile photo" style={styles.image} resizeMode="cover" />
        ) : photo && file.isPending ? (
          <ActivityIndicator color={colors.gold} />
        ) : (
          <Text style={styles.initials}>{initials}</Text>
        )}
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  outer: { padding: 6, borderRadius: radius.md, borderWidth: 1.5, borderColor: colors.gold, backgroundColor: colors.surface, ...shadows.raised },
  inner: { flex: 1, borderRadius: radius.sm, overflow: 'hidden', backgroundColor: colors.primaryDark, alignItems: 'center', justifyContent: 'center' },
  image: { width: '100%', height: '100%' },
  initials: { ...typography.displayLarge, color: colors.gold },
});
