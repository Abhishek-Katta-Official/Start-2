import { useState } from 'react';
import { ActivityIndicator, StyleSheet, View } from 'react-native';
import { ApiError, identityApi, sessionStore, type OtpChallenge } from '@matrimony/api-client';
import { colors, spacing } from '@matrimony/config';
import type { OtpSignInPanelProps } from '../types/OtpSignInPanelProps';
import { FormCard } from './FormCard';
import { Notice } from './Notice';
import { PremiumButton } from './PremiumButton';
import { TextField } from './TextField';

export function OtpSignInPanel({ audience, onSignedIn }: OtpSignInPanelProps) {
  const [phoneNumber, setPhoneNumber] = useState('');
  const [code, setCode] = useState('');
  const [challenge, setChallenge] = useState<OtpChallenge | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [isBusy, setIsBusy] = useState(false);

  const run = async (action: () => Promise<void>) => {
    setError(null);
    setIsBusy(true);
    try {
      await action();
    } catch (caught) {
      setError(caught instanceof ApiError ? caught.message : 'Something went wrong. Check that the API is running.');
    } finally {
      setIsBusy(false);
    }
  };

  const requestCode = () =>
    run(async () => {
      const issued = await identityApi.requestOtp(phoneNumber);
      setChallenge(issued);
      setCode('');
    });

  const verifyCode = () =>
    run(async () => {
      if (!challenge) {
        return;
      }
      const session = await identityApi.verifyOtp(challenge.challengeId, code);
      if (audience === 'staff' && !session.user.isStaff) {
        setError('This portal is for bureau staff. Members should use the Public Portal.');
        return;
      }
      sessionStore.save(session);
      onSignedIn(session);
    });

  return (
    <FormCard
      title={challenge ? 'Enter the code' : audience === 'staff' ? 'Staff sign in' : 'Sign in or register'}
      subtitle={challenge ? `We sent a 6-digit code to ${challenge.phoneNumber}.` : 'Use your mobile number. No password needed.'}
    >
      {error && <Notice tone="danger" title={error} />}
      {challenge?.developmentCode && (
        <Notice tone="info" title={`Development code: ${challenge.developmentCode}`} message="Shown only in Development because no SMS provider is configured yet." />
      )}
      {challenge ? (
        <TextField label="6-digit code" value={code} onChangeText={setCode} keyboardType="number-pad" maxLength={6} />
      ) : (
        <TextField label="Mobile number" value={phoneNumber} onChangeText={setPhoneNumber} keyboardType="phone-pad" placeholder="98765 43210" maxLength={14} />
      )}
      <View style={styles.actions}>
        {isBusy ? (
          <ActivityIndicator color={colors.primary} />
        ) : challenge ? (
          <>
            <PremiumButton label="Verify and continue" onPress={verifyCode} />
            <PremiumButton label="Use another number" variant="ghost" onPress={() => setChallenge(null)} />
          </>
        ) : (
          <PremiumButton label="Send code" onPress={requestCode} />
        )}
      </View>
    </FormCard>
  );
}

const styles = StyleSheet.create({
  actions: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.sm, alignItems: 'center' },
});
