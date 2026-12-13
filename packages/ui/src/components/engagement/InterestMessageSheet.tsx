import { useState } from 'react';
import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import type { InterestMessageSheetProps } from '../../types/InterestMessageSheetProps';
import { InterestSheet } from './InterestSheet';
import { PremiumButton } from '../actions/PremiumButton';
import { TextField } from '../inputs/TextField';

export function InterestMessageSheet({ isVisible, title, onConfirm, onClose }: InterestMessageSheetProps) {
  const [message, setMessage] = useState('');
  return (
    <InterestSheet isVisible={isVisible} title={title} message="Keep it short and kind. Phone numbers, emails and links are not allowed." onClose={onClose}>
      <TextField label="Message" value={message} onChangeText={setMessage} multiline maxLength={500} isRequired />
      <View style={styles.actions}>
        <PremiumButton label="Send" variant="primary" onPress={() => message.trim() && onConfirm({ message: message.trim() })} />
        <PremiumButton label="Cancel" variant="ghost" onPress={onClose} />
      </View>
    </InterestSheet>
  );
}

const styles = StyleSheet.create({
  actions: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.sm },
});
