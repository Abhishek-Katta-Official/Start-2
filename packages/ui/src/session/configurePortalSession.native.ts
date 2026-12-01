import * as SecureStore from 'expo-secure-store';
import { configureClientPlatform, configureRefreshTokenStorage } from '@matrimony/api-client';

const tokenKey = 'matrimony.refresh-token';

export function configurePortalSession() {
  configureClientPlatform('native');
  configureRefreshTokenStorage({
    read: () => SecureStore.getItemAsync(tokenKey),
    write: (token) => (token ? SecureStore.setItemAsync(tokenKey, token) : SecureStore.deleteItemAsync(tokenKey)),
  });
}
