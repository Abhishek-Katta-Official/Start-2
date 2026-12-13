import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import { useDeviceClass } from '../../../hooks/useDeviceClass';
import { usePhotoGallery } from '../../../hooks/usePhotoGallery';
import type { PhotoGalleryProps } from '../../../types/PhotoGalleryProps';
import { OrnamentDivider } from '../../display/OrnamentDivider';
import { GalleryThumbnail } from './GalleryThumbnail';
import { PhotoLightbox } from './PhotoLightbox';

export function PhotoGallery({ title, photos, emptyMessage }: PhotoGalleryProps) {
  const gallery = usePhotoGallery(photos.length);
  const size = useDeviceClass() === 'mobile' ? 104 : 148;
  return (
    <View style={styles.card}>
      <Text accessibilityRole="header" style={styles.title}>{`${title} · ${photos.length}`}</Text>
      <OrnamentDivider />
      {photos.length === 0 ? (
        <Text style={styles.empty}>{emptyMessage}</Text>
      ) : (
        <View style={styles.grid}>
          {photos.map((photo, index) => (
            <GalleryThumbnail key={photo.id} photo={photo} size={size} label={`Open photo ${index + 1} of ${photos.length}`} onPress={() => gallery.open(index)} />
          ))}
        </View>
      )}
      <PhotoLightbox photos={photos} index={gallery.openIndex} onClose={gallery.close} onNext={gallery.next} onPrevious={gallery.previous} />
    </View>
  );
}

const styles = StyleSheet.create({
  card: { backgroundColor: colors.surface, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, padding: spacing.lg, gap: spacing.md, ...shadows.card },
  title: { ...typography.headline, color: colors.primaryDark, textAlign: 'center' },
  grid: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.md, justifyContent: 'center' },
  empty: { ...typography.body, color: colors.mutedText, textAlign: 'center' },
});
