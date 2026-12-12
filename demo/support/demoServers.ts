import { existsSync } from 'node:fs';
import path from 'node:path';
import { demoSettings } from './demoSettings';

const repoRoot = path.resolve(__dirname, '..', '..');
const installedDotnet = 'C:\\Program Files\\dotnet\\dotnet.exe';
const dotnet = existsSync(installedDotnet) ? `"${installedDotnet}"` : 'dotnet';
const portalEnvironment = { CI: '1', BROWSER: 'none', EXPO_PUBLIC_API_URL: demoSettings.apiUrl };

function startPortal(folder: string, url: string) {
  return {
    command: `npx expo start --web --port ${new URL(url).port}`,
    cwd: path.join(repoRoot, 'apps', folder),
    url,
    env: portalEnvironment,
    reuseExistingServer: true,
    timeout: 300_000,
    stdout: 'ignore' as const,
  };
}

export const demoServers = [
  {
    command: `${dotnet} run --project src/Host/Matrimony.Api`,
    cwd: repoRoot,
    url: `${demoSettings.apiUrl}/api/subscriptions/plans`,
    env: { ASPNETCORE_ENVIRONMENT: 'Development' },
    reuseExistingServer: true,
    timeout: 300_000,
    stdout: 'ignore' as const,
  },
  startPortal('public-portal', demoSettings.portalUrls.public),
  startPortal('data-entry-portal', demoSettings.portalUrls.dataEntry),
  startPortal('metadata-portal', demoSettings.portalUrls.metadata),
];
