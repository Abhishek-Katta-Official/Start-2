import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import { profileOptions } from '../../constants/profileOptions';
import type { ProfileGalleryCardProps } from '../../types/ProfileGalleryCardProps';
import { ActionRow } from '../actions/ActionRow';
import { FormCard } from '../layout/FormCard';
import { Notice } from '../feedback/Notice';
import { SelectField } from '../inputs/SelectField';
import { ProtectedPhoto } from './ProtectedPhoto';

export function ProfileGalleryCard({ photos }: ProfileGalleryCardProps) {
  const selected = photos.selected;
  return (
    <FormCard title="Gallery" subtitle="Up to 10 photos in all. New photos wait for moderation before other members see them. Tap a photo to manage it.">
      <ActionRow actions={[{ label: 'Add to gallery', onPress: photos.uploadGalleryPhoto }]} />
      {photos.gallery.length === 0 && <Notice tone="info" title="Your gallery is empty" message="Family, travel and hobby photos help others know you better." />}
      <View style={styles.grid}>
        {photos.gallery.map((photo) => (
          <ProtectedPhoto key={photo.id} photo={photo} isSelected={selected?.id === photo.id} onPress={() => photos.setSelected(photo)} />
        ))}
      </View>
      {selected?.rejectionReason && <Notice tone="danger" title="Photo rejected" message={selected.rejectionReason} />}
      {selected && (
        <SelectField label="Who can see this photo" options={profileOptions.photoVisibilities} selected={[selected.visibility]} onChange={(value) => value[0] && photos.changeVisibility(selected, value[0])} isRequired />
      )}
      {selected && (
        <ActionRow
          actions={[
            { label: 'Make profile photo', onPress: () => photos.makePrimary(selected), variant: 'gold' },
            { label: 'Delete photo', onPress: () => photos.remove(selected), variant: 'ghost' },
          ]}
        />
      )}
    </FormCard>
  );
}

const styles = StyleSheet.create({
  grid: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.md },
});
