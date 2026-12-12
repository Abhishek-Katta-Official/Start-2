import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { privacySafetyApi, privacySafetyKeys } from '@matrimony/api-client';
import { mapBlockedMembers } from '../mappers/privacyListMapper';
import { usePrivacyConfirmation } from './usePrivacyConfirmation';

export function useBlocks() {
  const queryClient = useQueryClient();
  const confirmation = usePrivacyConfirmation();
  const blocks = useQuery({ queryKey: privacySafetyKeys.blocks(), queryFn: () => privacySafetyApi.listBlocks() });
  const unblock = useMutation({
    mutationFn: privacySafetyApi.unblock,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: privacySafetyKeys.blocks() }).then(confirmation.cancel),
  });
  return { blocks, members: mapBlockedMembers(blocks.data), unblock, confirmation };
}
