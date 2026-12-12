import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { privacySafetyApi, privacySafetyKeys } from '@matrimony/api-client';
import { mapConsents } from '../mappers/privacyListMapper';
import { usePrivacyConfirmation } from './usePrivacyConfirmation';

export function useConsents() {
  const queryClient = useQueryClient();
  const confirmation = usePrivacyConfirmation();
  const consents = useQuery({ queryKey: privacySafetyKeys.consents(), queryFn: () => privacySafetyApi.listConsents() });
  const purposes = useQuery({ queryKey: privacySafetyKeys.purposes(), queryFn: () => privacySafetyApi.listPurposes() });
  const withdraw = useMutation({
    mutationFn: privacySafetyApi.withdrawConsent,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: privacySafetyKeys.consents() }).then(confirmation.cancel),
  });
  return { consents, views: mapConsents(consents.data, purposes.data), withdraw, confirmation };
}
