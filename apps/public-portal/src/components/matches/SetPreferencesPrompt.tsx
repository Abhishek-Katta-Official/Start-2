import { router } from 'expo-router';
import { Notice, PremiumButton } from '@matrimony/ui';

export function SetPreferencesPrompt() {
  return (
    <>
      <Notice tone="info" title="No recommendations today" message="Nobody meets both your Must Haves and theirs yet. Relax a Must Have or widen your partner preferences to see more people." />
      <PremiumButton label="Edit preferences" onPress={() => router.navigate('/profile-wizard')} />
    </>
  );
}
