import { Linking, Platform } from 'react-native';

export async function openDataUrl(dataUrl: string): Promise<void> {
  if (Platform.OS !== 'web') return Linking.openURL(dataUrl);
  const blob = await (await fetch(dataUrl)).blob();
  window.open(URL.createObjectURL(blob), '_blank', 'noopener');
}
