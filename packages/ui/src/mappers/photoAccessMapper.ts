import type { PhotoAccessState, ProfileView } from '@matrimony/api-client';
import type { PhotoAccessDisplay } from '../types/PhotoAccessDisplay';

const countText = (count: number) => (count === 1 ? '1 photo is' : `${count} photos are`);

const displays: Record<PhotoAccessState, (hidden: number) => PhotoAccessDisplay | null> = {
  Visible: () => null,
  None: () => ({ tone: 'info', title: 'No photos shared yet', message: 'This member has not shared any photos.', actionLabel: null }),
  AfterConnection: (hidden) => ({ tone: 'info', title: 'Photos visible after you connect', message: `${countText(hidden)} shown once you are connected.`, actionLabel: null }),
  RequestAvailable: (hidden) => ({ tone: 'info', title: 'Photos shared on request', message: `${countText(hidden)} shared when this member approves your request.`, actionLabel: 'Request photo' }),
  RequestPending: () => ({ tone: 'info', title: 'Request pending', message: 'The photos appear here once your request is approved.', actionLabel: null }),
  RequestDeclined: () => ({ tone: 'info', title: 'Not available right now', message: 'These photos cannot be requested at the moment.', actionLabel: null }),
};

export function mapPhotoAccess(view: Pick<ProfileView, 'photoAccess' | 'hiddenPhotoCount'>): PhotoAccessDisplay | null {
  return displays[view.photoAccess](view.hiddenPhotoCount);
}
