import { router, type Href } from 'expo-router';

export const openMember = (userId: string) => router.push(`/members/${userId}` as Href);
