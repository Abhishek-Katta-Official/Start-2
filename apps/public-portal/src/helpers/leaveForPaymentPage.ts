import { Linking, Platform } from 'react-native';
import { router, type Href } from 'expo-router';

export function leaveForPaymentPage(checkoutUrl: string, statusRoute: Href) {
  if (Platform.OS === 'web') return window.location.assign(checkoutUrl);
  return Linking.openURL(checkoutUrl).then(() => router.replace(statusRoute));
}
