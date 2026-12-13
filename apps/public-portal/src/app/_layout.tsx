import { QueryClientProvider } from '@tanstack/react-query';
import { StatusBar } from 'expo-status-bar';
import { configureApiBaseUrl } from '@matrimony/api-client';
import { heritageSkin } from '@matrimony/skin-heritage';
import { configurePortalSession, SkinProvider, usePremiumFonts } from '@matrimony/ui';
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
    <SkinProvider skin={heritageSkin}>
      <QueryClientProvider client={queryClient}>
        <StatusBar style="dark" />
        <PortalShell />
      </QueryClientProvider>
    </SkinProvider>
  );
}
