import { ActivityIndicator, Image, StyleSheet } from 'react-native';
import { colors } from '@matrimony/config';
import { useProtectedFile } from '../../../hooks/useProtectedFile';
import type { LightboxImageProps } from '../../../types/LightboxImageProps';

export function LightboxImage({ contentPath, label }: LightboxImageProps) {
  const file = useProtectedFile(contentPath);
  return file.data ? <Image source={{ uri: file.data }} accessibilityLabel={label} style={styles.image} resizeMode="contain" /> : <ActivityIndicator color={colors.gold} />;
}

const styles = StyleSheet.create({
  image: { width: '100%', height: '100%' },
});
