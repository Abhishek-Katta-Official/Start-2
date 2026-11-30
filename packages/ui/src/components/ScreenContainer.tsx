import { ScrollView, StyleSheet, Text, View } from 'react-native';
import { colors, layout, spacing, typography } from '@matrimony/config';
import { useDeviceClass } from '../hooks/useDeviceClass';
import type { ScreenContainerProps } from '../types/ScreenContainerProps';

export function ScreenContainer({ title, overline, subtitle, children }: ScreenContainerProps) {
  const isMobile = useDeviceClass() === 'mobile';

  return (
    <ScrollView style={styles.screen} contentContainerStyle={{ padding: isMobile ? spacing.md : spacing.xl }}>
      <View style={styles.inner}>
        <View style={styles.heading}>
          {overline && <Text style={styles.overline}>{overline}</Text>}
          <Text accessibilityRole="header" style={isMobile ? styles.titleMobile : styles.title}>
            {title}
          </Text>
          {subtitle && <Text style={styles.subtitle}>{subtitle}</Text>}
        </View>
        {children}
      </View>
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  screen: { backgroundColor: colors.background },
  inner: { width: '100%', maxWidth: layout.contentMaxWidth, alignSelf: 'center', gap: spacing.lg },
  heading: { gap: spacing.xs },
  overline: { ...typography.overline, color: colors.gold },
  title: { ...typography.displayLarge, color: colors.primaryDark },
  titleMobile: { ...typography.displayMedium, color: colors.primaryDark },
  subtitle: { ...typography.body, color: colors.mutedText },
});
