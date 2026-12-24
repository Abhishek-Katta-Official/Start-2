import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import { shortDate } from '../../formatting/shortDate';
import { describeProposalAnswer, describeProposalPerson, mapProposalStatus } from '../../mappers/matchmakerMapper';
import type { MatchmakerProposalSummaryProps } from '../../types/MatchmakerProposalSummaryProps';
import { StatusBadge } from '../feedback/StatusBadge';

export function MatchmakerProposalSummary({ proposal, children }: MatchmakerProposalSummaryProps) {
  return (
    <View style={styles.card}>
      <Text accessibilityRole="header" style={styles.name}>{proposal.displayName}</Text>
      <Text style={styles.meta}>{describeProposalPerson(proposal)}</Text>
      <StatusBadge {...mapProposalStatus(proposal.status)} />
      <Text style={styles.text}>{`Why this match: ${proposal.reason}`}</Text>
      <Text style={styles.meta}>{proposal.status === 'Presented' ? `Answer by ${shortDate(proposal.expiresOn)}` : describeProposalAnswer(proposal)}</Text>
      {!proposal.isAvailable && <Text style={styles.meta}>This profile is no longer available.</Text>}
      {children}
    </View>
  );
}

const styles = StyleSheet.create({
  card: { gap: spacing.sm, padding: spacing.md, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border },
  name: { ...typography.title, color: colors.primaryDark },
  meta: { ...typography.body, color: colors.mutedText },
  text: { ...typography.body, color: colors.text },
});
