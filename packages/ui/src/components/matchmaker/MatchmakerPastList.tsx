import { StyleSheet, Text } from 'react-native';
import { colors, typography } from '@matrimony/config';
import { describePastAssignment } from '../../mappers/matchmakerMapper';
import type { MatchmakerPastListProps } from '../../types/MatchmakerPastListProps';
import { FormCard } from '../layout/FormCard';

export function MatchmakerPastList({ assignments }: MatchmakerPastListProps) {
  return assignments.length === 0 ? null : (
    <FormCard title="Past matchmakers">
      {assignments.map((assignment) => <Text key={assignment.id} style={styles.line}>{describePastAssignment(assignment)}</Text>)}
    </FormCard>
  );
}

const styles = StyleSheet.create({ line: { ...typography.body, color: colors.mutedText } });
