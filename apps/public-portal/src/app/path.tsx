import { colors } from '@matrimony/config';
import { InfoCard, Notice, PremiumButton, ResponsiveGrid, ScreenContainer, describeError } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { useChoosePath } from '../hooks/useChoosePath';
import { useMyProfile } from '../hooks/useMyProfile';

function PathChoice() {
  const isPublished = useMyProfile().data?.status === 'Published';
  const chooser = useChoosePath();
  return !isPublished ? (
    <Notice tone="warning" title="Finish verification first" message="You can choose a path once a matchmaker has published your profile." />
  ) : (
    <>
      {chooser.error && <Notice tone="danger" title={describeError(chooser.error) ?? ''} />}
      <ResponsiveGrid>
        <InfoCard title="Path A · Self-service" value="Digital" description="Choose a plan from Free to Luxury, search and filter profiles, and view matches yourself." accentColor={colors.accentEmerald} />
        <InfoCard title="Path B · Assisted" value="Bureau" description="Choose a local branch and a matchmaker who checks your profile and suggests matches. They act for you only with your permission." accentColor={colors.gold} />
      </ResponsiveGrid>
      <ResponsiveGrid>
        <PremiumButton label="Go self-service" onPress={() => chooser.mutate('SelfService')} />
        <PremiumButton label="Choose a bureau" variant="gold" onPress={() => chooser.mutate('Assisted')} />
      </ResponsiveGrid>
    </>
  );
}

export default function PathScreen() {
  return (
    <ScreenContainer overline="Phase 2 · Matchmaking path" title="Choose your path" subtitle="You can change this later.">
      <RequireSession>
        <PathChoice />
      </RequireSession>
    </ScreenContainer>
  );
}
