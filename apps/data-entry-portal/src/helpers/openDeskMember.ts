import { router, type Href } from 'expo-router';

export const openDeskMember = (userId: string) => router.push(`/desk/${userId}` as Href);
