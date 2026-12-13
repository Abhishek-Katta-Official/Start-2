import { Image, StyleSheet } from 'react-native';
import { useProtectedFile } from '../../../hooks/useProtectedFile';
import type { LightboxImageProps } from '../../../types/LightboxImageProps';
import { PopupSurface } from '../../feedback/PopupSurface';

export function LightboxImage({ contentPath, label }: LightboxImageProps) {
  const file = useProtectedFile(contentPath);
  return (
    <PopupSurface isLoading={file.isLoading} hasFailed={file.isError} onRetry={() => void file.refetch()} messages={['Opening the photo', 'Sharpening the details', 'Almost there']} style={styles.image}>
      {file.data && <Image source={{ uri: file.data }} accessibilityLabel={label} style={styles.image} resizeMode="contain" />}
    </PopupSurface>
  );
}

const styles = StyleSheet.create({
  image: { width: '100%', height: '100%' },
});