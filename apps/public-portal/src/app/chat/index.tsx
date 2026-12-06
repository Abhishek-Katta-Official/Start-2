import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function ChatScreen() {
  return (
    <ScreenContainer overline="Public Portal" title="Chat" subtitle="Conversations with members who accepted your interest.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Messages"
          description="Real-time chat."
          baseUrl={apiBaseUrl}
          route="chat"
          accentColor={colors.accentEmerald}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
