import { View } from 'react-native';
import { spacing } from '@matrimony/config';
import { profileModerationApi } from '@matrimony/api-client';
import { ActionRow, Notice, ProtectedPhoto, countLabel } from '@matrimony/ui';
import type { ModerationListProps } from '../../types/ModerationListProps';
import { RejectionForm } from '../RejectionForm';

export function PhotoModerationList({ moderation }: ModerationListProps) {
  const { photos, run, rejection } = moderation;
  return (
    <>
      {moderation.action.error && <Notice tone="danger" title={moderation.action.error} />}
      <Notice tone="info" title={countLabel(photos.data?.length ?? 0, 'photo waiting', 'photos waiting')} message="Approve photos that clearly show the member. Rejected photos are never shown and the member sees your reason." />
      {photos.data?.map((photo) => (
        <View key={photo.id} style={{ flexDirection: 'row', gap: spacing.md, alignItems: 'center', flexWrap: 'wrap' }}>
          <ProtectedPhoto photo={photo} />
          <ActionRow actions={[{ label: 'Approve', onPress: () => run(() => profileModerationApi.approvePhoto(photo.id)) }, { label: 'Reject', onPress: () => rejection.begin(photo.id), variant: 'ghost' }]} />
        </View>
      ))}
      {rejection.rejectingId && <RejectionForm rejection={rejection} onSubmit={() => run(() => profileModerationApi.rejectPhoto(rejection.rejectingId!, rejection.reason).then(rejection.cancel))} />}
    </>
  );
}
