import { createSearchWorkspaceApi } from './createSearchWorkspaceApi';

export const searchApi = {
  mine: createSearchWorkspaceApi('search/me'),
  staff: createSearchWorkspaceApi('search/staff'),
  forMember: (memberUserId: string) => createSearchWorkspaceApi(`search/members/${memberUserId}`),
};
