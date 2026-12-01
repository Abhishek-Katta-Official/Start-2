import type { RefreshTokenStorage } from '../types/RefreshTokenStorage';

const memoryStorage: RefreshTokenStorage = { read: async () => null, write: async () => undefined };

let storage: RefreshTokenStorage = memoryStorage;

export const configureRefreshTokenStorage = (next: RefreshTokenStorage) => {
  storage = next;
};

export const refreshTokenStorage: RefreshTokenStorage = {
  read: () => storage.read(),
  write: (token) => storage.write(token),
};
