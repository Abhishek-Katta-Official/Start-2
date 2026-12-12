import { useQueryClient } from '@tanstack/react-query';
import { profilePhotoRequestsApi, type ProfileView } from '@matrimony/api-client';
import { useAsyncAction } from './useAsyncAction';

export function useRequestPhoto(view: ProfileView) {
  const client = useQueryClient();
  const action = useAsyncAction();
  const request = () => action.run(() => profilePhotoRequestsApi.request(view.profileId).then(() => client.invalidateQueries({ queryKey: profilePhotoRequestsApi.keys.view(view.profileId) })));
  return { request, error: action.error, isBusy: action.isBusy };
}
