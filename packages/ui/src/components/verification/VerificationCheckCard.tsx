import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import { useVerificationChanges } from '../../hooks/useVerificationChanges';
import { mapVerificationActions } from '../../mappers/verificationActionMapper';
import type { VerificationCheckCardProps } from '../../types/VerificationCheckCardProps';
import { ActionRow } from '../actions/ActionRow';
import { StatusBadge } from '../feedback/StatusBadge';
import { FormCard } from '../layout/FormCard';
import { ChangeError } from '../members/ChangeError';
import { VerificationEvidenceList } from './VerificationEvidenceList';
import { VerificationStepForm } from './VerificationStepForm';

export function VerificationCheckCard({ check, api, onChanged }: VerificationCheckCardProps) {
  const changes = useVerificationChanges(api, onChanged);
  return (
    <FormCard title={check.type.title} subtitle={check.type.purpose}>
      <StatusBadge label={check.statusLabel} tone={check.statusTone} />
      {check.details.length > 0 && <View style={styles.details}>{check.details.map((line) => <Text key={line} style={styles.line}>{line}</Text>)}</View>}
      {check.message && <Text style={styles.message}>{check.message}</Text>}
      <VerificationEvidenceList check={check} changes={changes} />
      <ChangeError error={changes.error} />
      {changes.step ? <VerificationStepForm check={check} changes={changes} /> : !changes.isBusy && <ActionRow actions={mapVerificationActions(check, changes)} />}
    </FormCard>
  );
}

const styles = StyleSheet.create({
  details: { gap: spacing.xxs },
  line: { ...typography.body, color: colors.mutedText },
  message: { ...typography.body, color: colors.text },
});
