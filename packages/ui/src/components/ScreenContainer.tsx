import { ScrollView, StyleSheet, Text, View } from 'react-native';
import { colors, layout, spacing } from '@matrimony/config';
import type { ScreenContainerProps } from '../types/ScreenContainerProps';

export function ScreenContainer({ title, subtitle, children }: ScreenContainerProps) {
  return (
    <ScrollView contentContainerStyle={styles.scroll}>
      <View style={styles.inner}>
        <Text accessibilityRole="header" style={styles.title}>
          {title}
        </Text>
        {subtitle && <Text style={styles.subtitle}>{subtitle}</Text>}
        {children}
      </View>
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  scroll: { padding: spacing.md },
  inner: { width: '100%', maxWidth: layout.contentMaxWidth, alignSelf: 'center', gap: spacing.md },
  title: { color: colors.text, fontSize: 24, fontWeight: '700' },
  subtitle: { color: colors.mutedText, fontSize: 15 },
});
