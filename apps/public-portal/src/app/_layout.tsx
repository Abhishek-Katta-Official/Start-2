import { QueryClientProvider } from '@tanstack/react-query';
import { StatusBar } from 'expo-status-bar';
import { configureApiBaseUrl, useRealtimeConnection } from '@matrimony/api-client';
import { colorMode } from '@matrimony/config';
import { heritageSkin } from '@matrimony/skin-heritage';
import { configurePortalSession, SkinProvider, usePremiumFonts, useSystemColorModeReload } from '@matrimony/ui';
import { PortalShell } from '../components/PortalShell';
import { apiBaseUrl } from '../constants/apiBaseUrl';
import { queryClient } from '../constants/queryClient';

configureApiBaseUrl(apiBaseUrl);
configurePortalSession();

export default function RootLayout() {
  const areFontsReady = usePremiumFonts();
  useSystemColorModeReload();
  useRealtimeConnection();

  if (!areFontsReady) {
    return null;
  }

  return (
    <SkinProvider skin={heritageSkin}>
      <QueryClientProvider client={queryClient}>
        <StatusBar style={colorMode === 'dark' ? 'light' : 'dark'} />
        <PortalShell />
      </QueryClientProvider>
    </SkinProvider>
  );
}
