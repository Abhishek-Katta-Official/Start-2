import { useState } from 'react';
import type { VerificationCase, VerificationWorkspaceApi } from '@matrimony/api-client';
import { verificationFileTypes } from '../constants/verificationFileTypes';
import { pickUploadFile } from '../helpers/pickUploadFile';
import type { VerificationChanges } from '../types/VerificationChanges';
import type { VerificationStep } from '../types/VerificationStep';
import { useAsyncAction } from './useAsyncAction';

const pickAndUpload = async (api: VerificationWorkspaceApi, item: VerificationCase) => {
  const picked = await pickUploadFile(verificationFileTypes);
  if (picked) await api.addEvidence(item.id, picked.file, picked.name);
};

export function useVerificationChanges(api: VerificationWorkspaceApi, onChanged: () => Promise<unknown>): VerificationChanges {
  const [step, open] = useState<VerificationStep | null>(null);
  const action = useAsyncAction();
  const run = (work: () => Promise<unknown>) => void action.run(() => work().then(() => open(null)).finally(onChanged));
  return {
    step,
    error: action.error,
    isBusy: action.isBusy,
    open,
    cancel: () => open(null),
    request: (type) => run(() => api.request(type.code, type.policyVersion)),
    upload: (item) => run(() => pickAndUpload(api, item)),
    remove: (item, evidenceId) => run(() => api.removeEvidence(item.id, evidenceId)),
    submit: (item) => run(() => api.submit(item.id)),
    withdraw: (item) => run(() => api.withdraw(item.id)),
    appeal: (item, description) => run(() => api.appeal(item.id, description)),
  };
}
