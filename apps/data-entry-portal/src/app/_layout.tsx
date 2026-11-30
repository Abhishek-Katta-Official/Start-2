import { QueryClientProvider } from '@tanstack/react-query';
import { router, Slot, usePathname, type Href } from 'expo-router';
import { StatusBar } from 'expo-status-bar';
import { NavigationShell } from '@matrimony/ui';
import { navigationItems } from '../constants/navigationItems';
import { queryClient } from '../constants/queryClient';

export default function RootLayout() {
  const pathname = usePathname();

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
