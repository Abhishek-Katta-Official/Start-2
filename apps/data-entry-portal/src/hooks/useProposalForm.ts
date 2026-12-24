import { useState } from 'react';
import type { DeskMemberDetail } from '@matrimony/api-client';
import { describeProposalCandidate, listProposalCandidates } from '../mappers/proposalCandidateMapper';
import { usePublishedProfiles } from './usePublishedProfiles';

export function useProposalForm(detail: DeskMemberDetail) {
  const { published, error } = usePublishedProfiles();
  const [choice, setChoice] = useState<string[]>([]);
  const [reason, setReason] = useState('');
  const candidates = listProposalCandidates(published, detail);
  const reset = () => [setChoice([]), setReason('')];
  return { error, choice, setChoice, reason, setReason, reset, candidates, candidate: candidates.find((card) => describeProposalCandidate(card) === choice[0]) };
}
