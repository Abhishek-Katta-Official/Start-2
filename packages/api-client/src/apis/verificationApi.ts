import { createVerificationWorkspaceApi } from './createVerificationWorkspaceApi';

export const verificationApi = {
  mine: createVerificationWorkspaceApi('verification/me'),
  forMember: (memberUserId: string) => createVerificationWorkspaceApi(`verification/members/${memberUserId}`),
};
