import { useQuery, useQueryClient } from '@tanstack/react-query';
import { verificationKeys, verificationReviewApi } from '@matrimony/api-client';
import { describeError, openDataUrl, useAsyncAction } from '@matrimony/ui';
import type { CheckReview } from '../types/CheckReview';

export function useCheckReview(caseId: string): CheckReview {
  const client = useQueryClient();
  const file = useQuery({ queryKey: verificationKeys.review(caseId), queryFn: () => verificationReviewApi.open(caseId) });
  const audit = useQuery({ queryKey: verificationKeys.audit(caseId), queryFn: () => verificationReviewApi.listAudit(caseId), retry: false });
  const action = useAsyncAction();
  const run = (work: () => Promise<unknown>) => void action.run(() => work().then(() => client.invalidateQueries({ queryKey: verificationKeys.all })));
  return {
    file: file.data, audit: audit.data ?? [], isPending: file.isPending, isBusy: action.isBusy, error: action.error ?? describeError(file.error),
    claim: () => run(() => verificationReviewApi.claim(caseId)),
    openEvidence: (evidenceId) => run(() => verificationReviewApi.readEvidence(caseId, evidenceId).then(openDataUrl)),
    decide: (request) => run(() => verificationReviewApi.decide(caseId, request)),
  };
}
