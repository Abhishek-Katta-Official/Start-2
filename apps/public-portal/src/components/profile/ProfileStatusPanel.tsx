import { colors } from '@matrimony/config';
import { InfoCard, Notice, ResponsiveGrid, StatusBadge, humanize } from '@matrimony/ui';
import { mapProfileStatusNotice, mapStatusTone } from '../../mappers/profileStatusMapper';
import type { ProfileStatusPanelProps } from '../../types/ProfileStatusPanelProps';
import { ProfileActions } from './ProfileActions';

export function ProfileStatusPanel({ member, profile }: ProfileStatusPanelProps) {
  const status = profile?.status ?? 'Draft';
  const notice = mapProfileStatusNotice(profile);
  return (
    <>
      <ResponsiveGrid>
        <InfoCard title="Completion" value={`${profile?.completionPercent ?? 0}%`} description="Fill every section for better matches." accentColor={colors.gold} />
        <InfoCard title="Profile for" value={humanize(member.profileFor)} description={`Created as ${humanize(member.creationMode)}`} accentColor={colors.accentPlum} />
        <InfoCard title="Matchmaking path" value={humanize(member.matchmakingPath)} description="Self-service or an assisted bureau." accentColor={colors.accentEmerald} />
      </ResponsiveGrid>
      <StatusBadge label={status} tone={mapStatusTone(status)} />
      {notice && <Notice {...notice} />}
      <ProfileActions status={status} />
    </>
  );
}
