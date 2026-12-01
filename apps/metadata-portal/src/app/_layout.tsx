import { QueryClientProvider } from '@tanstack/react-query';
import { StatusBar } from 'expo-status-bar';
import { configureApiBaseUrl } from '@matrimony/api-client';
import { configurePortalSession, usePremiumFonts } from '@matrimony/ui';
import { PortalShell } from '../components/PortalShell';
import { apiBaseUrl } from '../constants/apiBaseUrl';
import { queryClient } from '../constants/queryClient';

configureApiBaseUrl(apiBaseUrl);
configurePortalSession();

export default function RootLayout() {
  const areFontsReady = usePremiumFonts();

  if (!areFontsReady) {
    return null;
  }

  return (
    <QueryClientProvider client={queryClient}>
      <StatusBar style="light" />
      <PortalShell />
    </QueryClientProvider>
  );
}
