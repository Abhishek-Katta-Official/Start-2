import { Modal, Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import { useDeviceClass } from '../../hooks/useDeviceClass';
import type { InterestSheetProps } from '../../types/InterestSheetProps';
import { PopupSurface } from '../feedback/PopupSurface';

export function InterestSheet({ isVisible, title, message, isLoading, hasFailed, onRetry, onClose, children }: InterestSheetProps) {
  const isMobile = useDeviceClass() === 'mobile';
  return (
    <Modal visible={isVisible} transparent animationType={isMobile ? 'slide' : 'fade'} onRequestClose={onClose}>
      <View style={[styles.layer, isMobile ? styles.bottom : styles.centre]}>
        <Pressable accessibilityRole="button" accessibilityLabel="Close" onPress={onClose} style={styles.backdrop} />
        <PopupSurface isLoading={isLoading} hasFailed={hasFailed} onRetry={onRetry} style={[styles.sheet, isMobile ? styles.sheetMobile : styles.sheetDialog]}>
          <View accessibilityViewIsModal style={styles.content}>
            <Text accessibilityRole="header" style={styles.title}>{title}</Text>
            {message && <Text style={styles.message}>{message}</Text>}
            {children}
          </View>
        </PopupSurface>
      </View>
    </Modal>
  );
}

const styles = StyleSheet.create({
  layer: { flex: 1 },
  bottom: { justifyContent: 'flex-end' },
  centre: { justifyContent: 'center', alignItems: 'center', padding: spacing.lg },
  backdrop: { position: 'absolute', top: 0, right: 0, bottom: 0, left: 0, backgroundColor: colors.primaryDark, opacity: 0.4 },
  sheet: { backgroundColor: colors.surface, ...shadows.raised },
  sheetMobile: { borderTopLeftRadius: radius.lg, borderTopRightRadius: radius.lg },
  sheetDialog: { borderRadius: radius.lg, width: '100%', maxWidth: 520 },
  content: { padding: spacing.lg, gap: spacing.md },
  title: { ...typography.title, color: colors.text },
  message: { ...typography.body, color: colors.mutedText },
});