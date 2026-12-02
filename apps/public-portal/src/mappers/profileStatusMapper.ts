import type { MyProfile } from '@matrimony/api-client';
import type { BadgeTone, NoticeProps } from '@matrimony/ui';

const statusTones: Record<MyProfile['status'], BadgeTone> = {
  Draft: 'pending',
  Submitted: 'pending',
  Published: 'verified',
  Rejected: 'rejected',
  Suspended: 'rejected',
  Unpublished: 'pending',
  Archived: 'rejected',
};

export const mapStatusTone = (status: MyProfile['status']): BadgeTone => statusTones[status];

const mapStatusNotices = (profile: MyProfile | null): Partial<Record<MyProfile['status'], NoticeProps>> => ({
  Submitted: { tone: 'info', title: 'Waiting for verification', message: 'A matchmaker will review your profile shortly.' },
  Published: { tone: 'success', title: 'Your profile is verified and published', message: 'Choose how you want to find matches.' },
  Rejected: { tone: 'danger', title: 'Changes requested', message: profile?.rejectionReason ?? undefined },
  Unpublished: { tone: 'info', title: 'Your profile is hidden', message: profile?.unpublishReason ?? 'Publish it again when you are ready to be found.' },
  Archived: { tone: 'warning', title: 'Your profile is archived', message: 'Ask your bureau to restore it if you want to continue.' },
});

export const mapProfileStatusNotice = (profile: MyProfile | null): NoticeProps | null =>
  mapStatusNotices(profile)[profile?.status ?? 'Draft'] ?? null;
