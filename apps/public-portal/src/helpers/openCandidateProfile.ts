import { router } from 'expo-router';

export const openCandidateProfile = (profileId: string) => router.navigate({ pathname: '/profile-view/[profileId]', params: { profileId } });
