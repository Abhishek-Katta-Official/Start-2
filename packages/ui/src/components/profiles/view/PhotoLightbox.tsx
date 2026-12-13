import { Modal, Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import type { PhotoLightboxProps } from '../../../types/PhotoLightboxProps';
import { LightboxImage } from './LightboxImage';

export function PhotoLightbox({ photos, index, onClose, onNext, onPrevious }: PhotoLightboxProps) {
  const photo = index === null ? null : photos[index];
  return (
    <Modal visible={!!photo} transparent animationType="fade" onRequestClose={onClose}>
      <View style={styles.backdrop}>
        <View style={styles.toolbar}>
          <Text style={styles.counter}>{index === null ? '' : `${index + 1} of ${photos.length}`}</Text>
          <Pressable accessibilityRole="button" accessibilityLabel="Close gallery" onPress={onClose} style={styles.control}>
            <Text style={styles.controlText}>×</Text>
          </Pressable>
        </View>
        <View style={styles.stage}>
          {photos.length > 1 && (
            <Pressable accessibilityRole="button" accessibilityLabel="Previous photo" onPress={onPrevious} style={styles.control}>
              <Text style={styles.controlText}>‹</Text>
            </Pressable>
          )}
          <View style={styles.frame}>{photo && <LightboxImage key={photo.id} contentPath={photo.contentPath} label={`Photo ${(index ?? 0) + 1}`} />}</View>
          {photos.length > 1 && (
            <Pressable accessibilityRole="button" accessibilityLabel="Next photo" onPress={onNext} style={styles.control}>
              <Text style={styles.controlText}>›</Text>
            </Pressable>
          )}
        </View>
      </View>
    </Modal>
  );
}

const styles = StyleSheet.create({
  backdrop: { flex: 1, backgroundColor: 'rgba(15, 5, 10, 0.92)', padding: spacing.lg, gap: spacing.md },
  toolbar: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center' },
  counter: { ...typography.overline, color: colors.gold },
  stage: { flex: 1, flexDirection: 'row', alignItems: 'center', gap: spacing.md },
  frame: { flex: 1, height: '100%', borderWidth: 1, borderColor: colors.gold, borderRadius: radius.md, padding: spacing.xs, alignItems: 'center', justifyContent: 'center' },
  control: { width: 44, height: 44, borderRadius: 22, borderWidth: 1, borderColor: colors.gold, alignItems: 'center', justifyContent: 'center' },
  controlText: { ...typography.headline, color: colors.gold, lineHeight: 28 },
});
