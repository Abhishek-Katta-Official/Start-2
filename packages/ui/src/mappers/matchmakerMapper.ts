import type { MatchmakerActivity, MatchmakerAssignment, MatchmakerPermission, MatchmakerProposal } from '@matrimony/api-client';
import { countLabel } from '../formatting/countLabel';
import { humanize } from '../formatting/humanize';
import { shortDate } from '../formatting/shortDate';
import type { BadgeTone } from '../types/BadgeTone';

const methodLabels = { Online: 'by you online', InPerson: 'at the branch', Phone: 'over the phone' } as const;

const proposalStatuses: Record<MatchmakerProposal['status'], { label: string; tone: BadgeTone }> = {
  Presented: { label: 'Waiting for an answer', tone: 'pending' },
  Interested: { label: 'Interested', tone: 'verified' },
  NotInterested: { label: 'Not interested', tone: 'rejected' },
  Withdrawn: { label: 'Taken back', tone: 'rejected' },
  Expired: { label: 'Ended without an answer', tone: 'rejected' },
};

export const describeAssignment = (assignment: MatchmakerAssignment) =>
  [`With you since ${shortDate(assignment.assignedOn)}`, countLabel(assignment.yearsOfExperience, 'year of experience', 'years of experience'), assignment.languages].filter(Boolean).join(' · ');

export const describePermissionRecord = (permission: MatchmakerPermission) =>
  permission.method === 'Online'
    ? `Given online on ${shortDate(permission.grantedOn)}.`
    : `Recorded by ${permission.recordedByName ?? 'your matchmaker'} ${methodLabels[permission.method]} on ${shortDate(permission.grantedOn)}.${permission.note ? ` Note: “${permission.note}”` : ''}`;

export const describeProposalPerson = (proposal: MatchmakerProposal) =>
  [proposal.age ? `${proposal.age}` : null, proposal.city, proposal.highestEducation, proposal.occupation].filter(Boolean).join(' · ');

export const mapProposalStatus = (status: MatchmakerProposal['status']) => proposalStatuses[status];

export const describeProposalAnswer = (proposal: MatchmakerProposal) =>
  [proposal.answeredOn ? `Answered ${shortDate(proposal.answeredOn)}` : null, proposal.answerReason ? humanize(proposal.answerReason) : null, proposal.answerNote ? `“${proposal.answerNote}”` : null].filter(Boolean).join(' · ');

export const describeActivity = (entry: MatchmakerActivity) =>
  [shortDate(entry.occurredOn), entry.title, entry.targetName, entry.actorName ? `by ${entry.actorName}` : null].filter(Boolean).join(' · ');

export const describePastAssignment = (assignment: MatchmakerAssignment) =>
  [assignment.displayName, `${shortDate(assignment.assignedOn)} to ${shortDate(assignment.endedOn)}`, assignment.endReason].filter(Boolean).join(' · ');
