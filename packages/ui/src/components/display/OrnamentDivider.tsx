import { StyleSheet } from 'react-native';
import type { OrnamentDividerProps } from '../../types/OrnamentDividerProps';
import { SkinAccent } from '../skin/SkinAccent';

export function OrnamentDivider({ isOnDark = false }: OrnamentDividerProps) {
  return <SkinAccent kind="rule" style={isOnDark ? styles.onDark : undefined} />;
}

const styles = StyleSheet.create({
  onDark: { opacity: 0.6 },
});