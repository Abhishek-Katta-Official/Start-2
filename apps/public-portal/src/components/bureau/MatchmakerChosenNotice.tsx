import { router } from 'expo-router';
import { ActionRow, Notice } from '@matrimony/ui';

export function MatchmakerChosenNotice() {
  return (
    <>
      <Notice tone="success" title="You have chosen a matchmaker" message="They can act for you only after you say what they may do." />
      <ActionRow actions={[{ label: 'Set what they may do', onPress: () => router.navigate('/matchmaker'), variant: 'secondary' }]} />
    </>
  );
}
