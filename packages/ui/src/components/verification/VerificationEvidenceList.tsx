import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import type { VerificationStepProps } from '../../types/VerificationStepProps';
import { PremiumButton } from '../actions/PremiumButton';

export function VerificationEvidenceList({ check, changes }: VerificationStepProps) {
  const item = check.latest;
  const canRemove = item?.status === 'EvidencePending';
  return (
    <>
      {canRemove && <Text style={styles.hint}>{`Accepted: ${check.type.acceptedEvidence.join(', ')}. PDF, JPG or PNG up to 10 MB.`}</Text>}
      {check.evidence.map((file) => (
        <View key={file.id} style={styles.row}>
          <Text style={styles.name} numberOfLines={1}>{file.fileName}</Text>
          {item && canRemove && <PremiumButton label="Remove" accessibilityLabel={`Remove ${file.fileName}`} variant="ghost" onPress={() => changes.remove(item, file.id)} />}
        </View>
      ))}
    </>
  );
}

const styles = StyleSheet.create({
  hint: { ...typography.caption, color: colors.mutedText },
  row: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: spacing.sm, paddingLeft: spacing.md, minHeight: 44, borderRadius: radius.sm, borderWidth: 1, borderColor: colors.border },
  name: { ...typography.body, color: colors.text, flexShrink: 1 },
});
