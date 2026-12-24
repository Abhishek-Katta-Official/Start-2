import type { DeskMemberDetail, ProfileCard } from '@matrimony/api-client';
import { describeProfileMeta } from '../helpers/describeProfileMeta';

export const listProposalCandidates = (published: ProfileCard[], detail: DeskMemberDetail): ProfileCard[] => {
  const gender = published.find((card) => card.ownerUserId === detail.member.memberUserId)?.gender;
  const open = detail.proposals.filter((proposal) => proposal.status === 'Presented' || proposal.status === 'Interested');
  return published.filter((card) => card.ownerUserId !== detail.member.memberUserId && (!gender || card.gender !== gender) && !open.some((proposal) => proposal.candidateUserId === card.ownerUserId));
};

export const describeProposalCandidate = (card: ProfileCard) => `${card.displayName} · ${describeProfileMeta(card)}`;
