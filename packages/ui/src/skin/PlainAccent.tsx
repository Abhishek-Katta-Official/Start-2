import { StyleSheet, View } from 'react-native';
import { colors } from '@matrimony/config';
import type { SkinAccentProps } from '../types/SkinAccentProps';

export function PlainAccent({ kind, style }: SkinAccentProps) {
  return kind === 'rule' ? <View accessibilityElementsHidden importantForAccessibility="no-hide-descendants" style={[styles.rule, style]} /> : null;
}

const styles = StyleSheet.create({
  rule: { height: 1, alignSelf: 'stretch', backgroundColor: colors.border },
});