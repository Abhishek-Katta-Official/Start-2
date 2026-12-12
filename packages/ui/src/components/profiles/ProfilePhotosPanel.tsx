import { View } from 'react-native';
import { spacing } from '@matrimony/config';
import { profileOptions } from '../../constants/profileOptions';
import { useProfilePhotos } from '../../hooks/useProfilePhotos';
import type { ProfilePanelProps } from '../../types/ProfilePanelProps';
import { ActionRow } from '../ActionRow';
import { ChoiceChips } from '../ChoiceChips';
import { FormCard } from '../FormCard';
import { Notice } from '../Notice';
import { PhotoRequestInbox } from './PhotoRequestInbox';
import { ProtectedPhoto } from './ProtectedPhoto';

export function ProfilePhotosPanel({ management }: ProfilePanelProps) {
  const photos = useProfilePhotos(management);
  const selected = photos.selected;
  return (
    <>
    <FormCard title="Photos" subtitle="JPG, PNG or WebP up to 5 MB, at most 10 photos. New photos wait for moderation before other members see them.">
      <ActionRow actions={[{ label: 'Upload a photo', onPress: photos.upload }]} />
      {(photos.photos.data ?? []).length === 0 && <Notice tone="info" title="No photos yet" message="Profiles with an approved photo get more interest." />}
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: spacing.md }}>
        {(photos.photos.data ?? []).map((photo) => <ProtectedPhoto key={photo.id} photo={photo} isSelected={selected?.id === photo.id} onPress={() => photos.setSelected(photo)} />)}
      </View>
      {selected?.rejectionReason && <Notice tone="danger" title="Photo rejected" message={selected.rejectionReason} />}
      {selected && <ChoiceChips label="Who can see this photo" options={profileOptions.photoVisibilities} selected={[selected.visibility]} onChange={(value) => value[0] && photos.changeVisibility(selected, value[0])} />}
      {selected && <ActionRow actions={[{ label: 'Make primary', onPress: () => photos.makePrimary(selected), variant: 'gold' }, { label: 'Delete photo', onPress: () => photos.remove(selected), variant: 'ghost' }]} />}
    </FormCard>
    <PhotoRequestInbox api={management.api} cacheKey={management.cacheKey} />
    </>
  );
}
