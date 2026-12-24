import { StyleSheet, View } from 'react-native';
import { colors, radius } from '@matrimony/config';

export function BellIcon() {
  return (
    <View style={styles.icon}>
      <View style={styles.dome} />
      <View style={styles.rim} />
      <View style={styles.clapper} />
    </View>
  );
}

const styles = StyleSheet.create({
  icon: { alignItems: 'center' },
  dome: { width: 14, height: 13, borderTopLeftRadius: 7, borderTopRightRadius: 7, borderWidth: 2, borderBottomWidth: 0, borderColor: colors.text },
  rim: { width: 20, height: 2, borderRadius: radius.pill, backgroundColor: colors.text },
  clapper: { width: 6, height: 3, marginTop: 1, borderBottomLeftRadius: 3, borderBottomRightRadius: 3, backgroundColor: colors.text },
});
