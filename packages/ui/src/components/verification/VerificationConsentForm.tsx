import { useState } from 'react';
import { StyleSheet, Text } from 'react-native';
import { colors, typography } from '@matrimony/config';
import type { VerificationStepProps } from '../../types/VerificationStepProps';
import { ActionRow } from '../actions/ActionRow';
import { PremiumButton } from '../actions/PremiumButton';
import { LabeledSwitch } from '../inputs/LabeledSwitch';

export function VerificationConsentForm({ check, changes }: VerificationStepProps) {
  const [hasConsent, setHasConsent] = useState(false);
  return (
    <>
      <Text style={styles.text}>{`Others will see “${check.type.badgeLabel}” with this note: ${check.type.scopeStatement}`}</Text>
      <LabeledSwitch label={`Agree to the ${check.type.title.toLowerCase()} check`} caption={check.type.consentText} value={hasConsent} onChange={setHasConsent} />
      <PremiumButton label="Agree and continue" variant="gold" isDisabled={!hasConsent || changes.isBusy} onPress={() => changes.request(check.type)} />
      <ActionRow actions={[{ label: 'Cancel', onPress: changes.cancel, variant: 'ghost' }]} />
    </>
  );
}

const styles = StyleSheet.create({ text: { ...typography.body, color: colors.text } });
