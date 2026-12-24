import type { MatchmakerProposal } from '@matrimony/api-client';
import type { ActionItem } from '../types/ActionItem';
import type { MatchmakerChanges } from '../types/MatchmakerChanges';

const mapAnswerActions = (proposal: MatchmakerProposal, changes: MatchmakerChanges, onDecline?: () => void): ActionItem[] =>
  proposal.status === 'Presented' && onDecline
    ? [
        { label: 'Interested', onPress: () => changes.answerProposal(proposal.id, { isInterested: true }), variant: 'secondary' },
        { label: 'Not for me', onPress: onDecline, variant: 'ghost' },
      ]
    : [];

const mapViewActions = (proposal: MatchmakerProposal, onViewProfile?: (profileId: string) => void): ActionItem[] => {
  const profileId = proposal.profileId;
  return profileId && proposal.isAvailable && onViewProfile ? [{ label: 'View profile', onPress: () => onViewProfile(profileId), variant: 'ghost' }] : [];
};

export const mapMatchmakerProposalActions = (proposal: MatchmakerProposal, changes: MatchmakerChanges, onDecline?: () => void, onViewProfile?: (profileId: string) => void): ActionItem[] => [
  ...mapAnswerActions(proposal, changes, onDecline),
  ...mapViewActions(proposal, onViewProfile),
];
