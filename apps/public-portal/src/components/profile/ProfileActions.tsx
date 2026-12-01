import { router } from 'expo-router';
import { useSession } from '@matrimony/api-client';
import { PremiumButton, ResponsiveGrid } from '@matrimony/ui';
import { useSignOut } from '../../hooks/useSignOut';
import type { ProfileActionsProps } from '../../types/ProfileActionsProps';

export function ProfileActions({ status }: ProfileActionsProps) {
  const session = useSession();
  const signOut = useSignOut();
  return (
    <ResponsiveGrid>
      {status !== 'Submitted' && <PremiumButton label={status === 'Published' ? 'Edit profile' : 'Continue profile'} onPress={() => router.navigate('/profile-wizard')} />}
      {status === 'Published' && <PremiumButton label="Choose matchmaking path" variant="gold" onPress={() => router.navigate('/path')} />}
      <PremiumButton label={`Sign out ${session?.user.phoneNumber ?? ''}`} variant="ghost" onPress={signOut} />
    </ResponsiveGrid>
  );
}
