import { createMatchmakerServiceApi } from './createMatchmakerServiceApi';

export const matchmakerApi = {
  mine: createMatchmakerServiceApi('matchmakers/my-service'),
  forMember: (memberUserId: string) => createMatchmakerServiceApi(`matchmakers/members/${memberUserId}/service`),
};
