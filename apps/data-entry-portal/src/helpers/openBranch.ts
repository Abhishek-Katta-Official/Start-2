import { router, type Href } from 'expo-router';

export const openBranch = (branchId: string) => router.push(`/branches/${branchId}` as Href);
