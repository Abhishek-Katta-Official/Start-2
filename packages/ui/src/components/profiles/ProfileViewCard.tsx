import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import { humanize } from '../../formatting/humanize';
import type { ProfileViewCardProps } from '../../types/ProfileViewCardProps';
import { FormCard } from '../FormCard';
import { Notice } from '../Notice';
import { ProfilePhotoAccessNotice } from './ProfilePhotoAccessNotice';
import { ProtectedPhoto } from './ProtectedPhoto';

export function ProfileViewCard({ view }: ProfileViewCardProps) {
  return (
    <FormCard title={`${view.displayName}${view.age ? `, ${view.age}` : ''}`} subtitle={view.headline ?? `Profile ${view.profileNumber}`}>
      <View style={styles.photos}>{view.photos.map((photo) => <ProtectedPhoto key={photo.id} photo={photo} />)}</View>
      <ProfilePhotoAccessNotice view={view} />
      {view.sections.map((section) => (
        <View key={section.section} style={styles.section}>
          <Text style={styles.heading}>{humanize(section.section)}</Text>
          {section.fields.map((field) => <Text key={field.code} style={styles.field}><Text style={styles.label}>{field.label}: </Text>{humanize(field.value)}</Text>)}
        </View>
      ))}
      {view.educations.map((education) => <Text key={education.id} style={styles.field}>{humanize(education.level)} · {education.qualification ?? ''} {education.institution ? `· ${education.institution}` : ''}</Text>)}
      {view.isBirthTimeUncertain && view.sections.some((section) => section.section === 'Horoscope') && <Notice tone="info" title="Approximate birth time" message="Horoscope details are based on an approximate or unknown birth time." />}
    </FormCard>
  );
}

const styles = StyleSheet.create({
  photos: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.md },
  section: { gap: spacing.xs, paddingVertical: spacing.sm },
  heading: { ...typography.label, color: colors.primary },
  field: { ...typography.body, color: colors.text },
  label: { ...typography.bodyStrong, color: colors.mutedText },
});
