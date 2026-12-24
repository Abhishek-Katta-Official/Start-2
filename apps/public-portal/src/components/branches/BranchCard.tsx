import { StyleSheet, Text } from 'react-native';
import { colors, typography } from '@matrimony/config';
import { FormCard, PremiumButton, StatusBadge, describeOpening, listOpeningHours } from '@matrimony/ui';
import { callPhone } from '../../helpers/callPhone';
import { listClosedDates } from '../../helpers/listClosedDates';
import type { BranchCardProps } from '../../types/BranchCardProps';

export function BranchCard({ branch }: BranchCardProps) {
  const details = [branch.address, ...listOpeningHours(branch.opening.periods), ...listClosedDates(branch.opening.closedDates), ...(branch.email ? [branch.email] : [])];
  return (
    <FormCard title={branch.name} subtitle={branch.city}>
      <StatusBadge label={describeOpening(branch.opening)} tone={branch.opening.isOpen ? 'verified' : 'pending'} />
      {details.map((line) => <Text key={line} style={styles.line}>{line}</Text>)}
      <PremiumButton label={`Call ${branch.phoneNumber}`} variant="secondary" onPress={() => callPhone(branch.phoneNumber)} />
    </FormCard>
  );
}

const styles = StyleSheet.create({ line: { ...typography.body, color: colors.mutedText } });
