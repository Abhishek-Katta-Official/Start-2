import type { DeskMemberDetail, ProfileCard } from '@matrimony/api-client';
import { describeProfileMeta } from '../helpers/describeProfileMeta';
import type { ProposalOption } from '../types/ProposalOption';

const isOpenFor = (detail: DeskMemberDetail, userId: string): boolean =>
  detail.proposals.some((proposal) => proposal.candidateUserId === userId && (proposal.status === 'Presented' || proposal.status === 'Interested'));

export const listProposalCandidates = (found: ProfileCard[], detail: DeskMemberDetail): ProfileCard[] =>
  found.filter((card) => !isOpenFor(detail, card.ownerUserId));

export const mapProposalOptions = (cards: ProfileCard[]): ProposalOption[] =>
  cards.map((card) => ({ card, label: [card.displayName, describeProfileMeta(card), card.profileNumber].filter(Boolean).join(' · ') }));
