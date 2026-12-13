import { Children } from 'react';
import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import { useDeviceClass } from '../../hooks/useDeviceClass';
import type { FormSectionProps } from '../../types/FormSectionProps';

export function FormSection({ title, children }: FormSectionProps) {
  const basis = useDeviceClass() === 'mobile' ? '100%' : '48%';
  return (
    <View style={styles.section}>
      <Text accessibilityRole="header" style={styles.title}>{title}</Text>
      <View style={styles.fields}>
        {Children.toArray(children).map((child, index) => (
          <View key={index} style={{ flexBasis: basis, flexGrow: 1 }}>{child}</View>
        ))}
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  section: { gap: spacing.md },
  title: { ...typography.title, color: colors.primaryDark },
  fields: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.md },
});
