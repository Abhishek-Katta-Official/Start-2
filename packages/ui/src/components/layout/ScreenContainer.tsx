import { ScrollView, StyleSheet, Text, View } from 'react-native';
import { colors, layout, spacing, typography } from '@matrimony/config';
import { useDeviceClass } from '../../hooks/useDeviceClass';
import type { ScreenContainerProps } from '../../types/ScreenContainerProps';
import { SkinAccent } from '../skin/SkinAccent';

const asideWidth = 360;

export function ScreenContainer({ title, overline, subtitle, actions, aside, children }: ScreenContainerProps) {
  const deviceClass = useDeviceClass();
  const isMobile = deviceClass === 'mobile';
  const hasSideColumn = !!aside && deviceClass === 'laptop';

  return (
    <ScrollView style={styles.screen} contentContainerStyle={{ padding: isMobile ? spacing.md : spacing.xl }}>
      <View style={[styles.inner, aside ? styles.innerWide : null]}>
        <View style={styles.heading}>
          {overline && (
            <View style={styles.overlineRow}>
              <SkinAccent kind="mark" size={14} />
              <Text style={styles.overline}>{overline}</Text>
            </View>
          )}
          <Text accessibilityRole="header" style={isMobile ? styles.titleMobile : styles.title}>
            {title}
          </Text>
          {subtitle && <Text style={styles.subtitle}>{subtitle}</Text>}
          {actions && <View style={styles.actions}>{actions}</View>}
        </View>
        <View style={hasSideColumn ? styles.columns : styles.stack}>
          <View style={styles.main}>{children}</View>
          {aside && <View style={hasSideColumn ? styles.aside : styles.stack}>{aside}</View>}
        </View>
      </View>
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  screen: { backgroundColor: colors.background },
  inner: { width: '100%', maxWidth: layout.contentMaxWidth, alignSelf: 'center', gap: spacing.lg },
  innerWide: { maxWidth: layout.contentMaxWidth + asideWidth },
  heading: { gap: spacing.xs, paddingBottom: spacing.sm, borderBottomWidth: 1, borderBottomColor: colors.border },
  overlineRow: { flexDirection: 'row', alignItems: 'center', gap: spacing.xs },
  overline: { ...typography.overline, color: colors.gold },
  title: { ...typography.displayLarge, color: colors.primaryDark },
  titleMobile: { ...typography.displayMedium, color: colors.primaryDark },
  subtitle: { ...typography.body, color: colors.mutedText },
  actions: { marginTop: spacing.xs },
  columns: { flexDirection: 'row', alignItems: 'flex-start', gap: spacing.lg },
  stack: { gap: spacing.lg },
  main: { flex: 1, gap: spacing.lg, minWidth: 0 },
  aside: { width: asideWidth, gap: spacing.lg },
});
