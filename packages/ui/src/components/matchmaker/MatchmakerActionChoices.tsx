import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import { toggleSelection } from '../../helpers/toggleSelection';
import type { MatchmakerActionChoicesProps } from '../../types/MatchmakerActionChoicesProps';
import { LabeledSwitch } from '../inputs/LabeledSwitch';

export function MatchmakerActionChoices({ actions, selected, onChange }: MatchmakerActionChoicesProps) {
  return (
    <>
      {actions.map((action) => (
        <View key={action.code} style={styles.choice}>
          <LabeledSwitch label={action.title} value={selected.includes(action.code)} onChange={() => onChange(toggleSelection(selected, action.code))} />
          <Text style={styles.text}>{action.description}</Text>
        </View>
      ))}
    </>
  );
}

const styles = StyleSheet.create({ choice: { gap: spacing.xxs }, text: { ...typography.caption, color: colors.mutedText } });
