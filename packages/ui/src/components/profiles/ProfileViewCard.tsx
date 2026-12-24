import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import { humanize } from '../../formatting/humanize';
import { mapEducationRows, mapSectionRows } from '../../mappers/profileDetailMapper';
import type { ProfileViewCardProps } from '../../types/ProfileViewCardProps';
import { VerifiedDetailsSection } from '../verification/VerifiedDetailsSection';
import { Notice } from '../feedback/Notice';
import { ProfilePhotoAccessNotice } from './ProfilePhotoAccessNotice';
import { PhotoGallery } from './view/PhotoGallery';
import { ProfileDetailSection } from './view/ProfileDetailSection';
import { ProfileHero } from './view/ProfileHero';

export function ProfileViewCard({ view, actions }: ProfileViewCardProps) {
  const galleryPhotos = view.photos.filter((photo) => photo.mediaType !== 'Horoscope');
  return (
    <View style={styles.page}>
      <ProfileHero view={view} actions={actions} />
      <VerifiedDetailsSection details={view.verifiedDetails} />
      <ProfilePhotoAccessNotice view={view} />
      <PhotoGallery title="Gallery" photos={galleryPhotos} emptyMessage="Photos are shared once this member allows it." />
      <View style={styles.sections}>
        {view.sections.map((section) => (
          <ProfileDetailSection key={section.section} title={humanize(section.section)} rows={mapSectionRows(section)} />
        ))}
        {view.educations.length > 0 && <ProfileDetailSection title="Education" rows={mapEducationRows(view.educations)} />}
      </View>
      {view.isBirthTimeUncertain && view.sections.some((section) => section.section === 'Horoscope') && (
        <Notice tone="info" title="Approximate birth time" message="Horoscope details are based on an approximate or unknown birth time." />
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  page: { gap: spacing.lg },
  sections: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.lg },
});
