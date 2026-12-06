import { useMutation, useQueryClient } from '@tanstack/react-query';
import { tenantKeys, tenantsApi } from '@matrimony/api-client';

export function useInvitationMutations(tenantId: string | null) {
  const queryClient = useQueryClient();
  const refresh = () => queryClient.invalidateQueries({ queryKey: tenantKeys.all });
  const invite = useMutation({ mutationFn: (email: string) => tenantsApi.invite(tenantId ?? '', email), onSuccess: refresh });
  const resend = useMutation({ mutationFn: (invitationId: string) => tenantsApi.resendInvitation(tenantId ?? '', invitationId), onSuccess: refresh });
  const revoke = useMutation({ mutationFn: (invitationId: string) => tenantsApi.revokeInvitation(tenantId ?? '', invitationId), onSuccess: refresh });
  return { invite, resend, revoke, error: invite.error ?? resend.error ?? revoke.error };
}
