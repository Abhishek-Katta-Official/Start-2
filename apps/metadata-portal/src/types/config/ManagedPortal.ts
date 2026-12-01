export interface ManagedPortal {
  key: string;
  name: string;
  themeKey: 'public' | 'dataEntry' | 'metadata';
  navigation: readonly string[];
  hasBanner: boolean;
}
