import { QueryClientProvider } from '@tanstack/react-query';
import { router, Slot, usePathname, type Href } from 'expo-router';
import { StatusBar } from 'expo-status-bar';
import { configureApiBaseUrl } from '@matrimony/api-client';
import { NavigationShell, usePremiumFonts } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';
import { navigationItems } from '../constants/navigationItems';
import { queryClient } from '../constants/queryClient';

configureApiBaseUrl(apiBaseUrl);

export default function RootLayout() {
  const pathname = usePathname();
  const areFontsReady = usePremiumFonts();

  if (!areFontsReady) {
    return null;
  }

  return (
    <QueryClientProvider client={queryClient}>
      <StatusBar style="light" />
      <NavigationShell
        title="Data Entry Portal"
        items={navigationItems}
        activePath={pathname}
        onNavigate={(path) => router.navigate(path as Href)}
      >
        <Slot />
      </NavigationShell>
    </QueryClientProvider>
  );
}
