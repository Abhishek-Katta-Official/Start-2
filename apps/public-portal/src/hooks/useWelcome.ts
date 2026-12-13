import { router, type Href } from 'expo-router';
import { usePortalUi, useSession } from '@matrimony/api-client';

export function useWelcome() {
  const portalUi = usePortalUi('public');
  const isSignedIn = !!useSession();
  const go = (path: string) => router.navigate((isSignedIn ? path : '/sign-in') as Href);
  return {
    banner: portalUi?.banner || 'Where families find their perfect match',
    primaryLabel: isSignedIn ? 'Continue my profile' : 'Begin your journey',
    startJourney: () => go('/profile'),
    visitBureau: () => go('/bureau'),
    open: (path: string) => router.navigate(path as Href),
  };
}
