import { ActivityIndicator, StyleSheet, View } from 'react-native';
import { colors, spacing } from '@matrimony/config';
import type { OtpSignInFieldsProps } from '../../types/OtpSignInFieldsProps';
import { PremiumButton } from '../actions/PremiumButton';
import { TextField } from '../inputs/TextField';

export function OtpSignInFields({ signIn }: OtpSignInFieldsProps) {
  return (
    <>
      {signIn.challenge ? (
        <TextField label="6-digit code" value={signIn.code} onChangeText={signIn.changeCode} keyboardType="number-pad" maxLength={6} />
      ) : (
        <TextField label="Mobile number" value={signIn.phoneNumber} onChangeText={signIn.changePhoneNumber} keyboardType="phone-pad" placeholder="98765 43210" maxLength={14} />
      )}
      <View style={styles.actions}>
        {signIn.isBusy && <ActivityIndicator color={colors.primary} />}
        {!signIn.isBusy && !signIn.challenge && <PremiumButton label="Send code" onPress={signIn.requestCode} />}
        {!signIn.isBusy && signIn.challenge && <PremiumButton label="Verify and continue" onPress={signIn.verifyCode} />}
        {!signIn.isBusy && signIn.challenge && <PremiumButton label="Use another number" variant="ghost" onPress={signIn.restart} />}
      </View>
    </>
  );
}

const styles = StyleSheet.create({
  actions: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.sm, alignItems: 'center' },
});
