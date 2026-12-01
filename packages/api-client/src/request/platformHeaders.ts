import { readClientPlatform } from '../apiConfiguration';

export const platformHeaders = (): Record<string, string> => (readClientPlatform() === 'native' ? { 'X-Client-Platform': 'native' } : {});
