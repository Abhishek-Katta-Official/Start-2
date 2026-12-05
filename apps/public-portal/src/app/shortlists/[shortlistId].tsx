import { useLocalSearchParams } from 'expo-router';
import { ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../../components/RequireSession';
import { ShortlistDetailBody } from '../../components/shortlists/ShortlistDetailBody';

export default function ShortlistDetailScreen() {
  const { shortlistId } = useLocalSearchParams<{ shortlistId: string }>();
  return (
    <ScreenContainer overline="Shortlists" title="Shortlist" subtitle="Set priority and review status, tag, take notes, set reminders and compare profiles side by side.">
      <RequireSession>
        <ShortlistDetailBody shortlistId={shortlistId} />
      </RequireSession>
    </ScreenContainer>
  );
}
