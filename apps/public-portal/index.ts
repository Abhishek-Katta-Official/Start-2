import * as SecureStore from 'expo-secure-store';
import { Platform } from 'react-native';
import { colorModeStorageKey } from './src/constants/colorModeStorageKey';

const holder = globalThis as { __matrimonyColorPreference?: string | null };
holder.__matrimonyColorPreference = Platform.OS === 'web' ? null : SecureStore.getItem(colorModeStorageKey);
require('expo-router/entry');