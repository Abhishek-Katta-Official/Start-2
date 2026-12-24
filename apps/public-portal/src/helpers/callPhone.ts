import { Linking } from 'react-native';

export const callPhone = (phoneNumber: string) => Linking.openURL(`tel:${phoneNumber.replace(/[^\d+]/g, '')}`);
