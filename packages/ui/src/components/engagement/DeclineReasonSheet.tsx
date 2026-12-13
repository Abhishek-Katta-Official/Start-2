import { useState } from 'react';
import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import { declineReasonOptions, mapDeclineReasonCode } from '../../mappers/declineReasonMapper';
import type { DeclineReasonSheetProps } from '../../types/DeclineReasonSheetProps';
import { SelectField } from '../inputs/SelectField';
import { InterestSheet } from './InterestSheet';
import { PremiumButton } from '../actions/PremiumButton';

export function DeclineReasonSheet({ isVisible, personName, onConfirm, onClose }: DeclineReasonSheetProps) {
  const [selected, setSelected] = useState<string[]>([]);
  return (
    <InterestSheet
      isVisible={isVisible}
      title={`Decline ${personName}'s interest`}
      message="Choosing a reason is optional. Only you and your matchmaker see it; they receive a kind message."
      onClose={onClose}
    >
      <SelectField label="Reason" options={declineReasonOptions} selected={selected} onChange={setSelected} />
      <View style={styles.actions}>
        <PremiumButton label="Confirm decline" variant="primary" onPress={() => onConfirm({ reasonCode: mapDeclineReasonCode(selected[0]) })} />
        <PremiumButton label="Cancel" variant="ghost" onPress={onClose} />
      </View>
    </InterestSheet>
  );
}

const styles = StyleSheet.create({
  actions: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.sm },
});
