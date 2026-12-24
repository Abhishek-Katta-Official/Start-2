import { StyleSheet, Text } from 'react-native';
import { colors, typography } from '@matrimony/config';
import { describeActivity } from '../../mappers/matchmakerMapper';
import type { MatchmakerActivityListProps } from '../../types/MatchmakerActivityListProps';
import { FormCard } from '../layout/FormCard';

export function MatchmakerActivityList({ activity }: MatchmakerActivityListProps) {
  return (
    <FormCard title="What was done for you">
      {activity.length === 0 && <Text style={styles.line}>Nothing has been done yet.</Text>}
      {activity.map((entry) => <Text key={entry.id} style={styles.line}>{describeActivity(entry)}</Text>)}
    </FormCard>
  );
}

const styles = StyleSheet.create({ line: { ...typography.body, color: colors.mutedText } });
