import { StyleSheet, Text, View } from 'react-native';
import type { NewMessageAnnouncerProps } from '../../types/NewMessageAnnouncerProps';

export function NewMessageAnnouncer({ sequence }: NewMessageAnnouncerProps) {
  return (
    <View accessibilityLiveRegion="polite" style={styles.hidden}>
      {sequence !== null && <Text key={sequence}>New message</Text>}
    </View>
  );
}

const styles = StyleSheet.create({
  hidden: { position: 'absolute', width: 1, height: 1, overflow: 'hidden', opacity: 0 },
});
