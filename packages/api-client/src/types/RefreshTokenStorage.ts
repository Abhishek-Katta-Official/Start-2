export interface RefreshTokenStorage {
  read: () => Promise<string | null>;
  write: (token: string | null) => Promise<void>;
}
