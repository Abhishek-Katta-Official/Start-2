import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import { PremiumButton } from './PremiumButton';
import type { ActionRowProps } from '../../types/ActionRowProps';

export function ActionRow({ actions }: ActionRowProps) {
  return (
    <View style={styles.row}>
      {actions.map((action, index) => (
        <PremiumButton key={action.label} label={action.label} onPress={action.onPress} variant={action.variant ?? (index === 0 ? 'primary' : 'secondary')} />
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.sm },
});
