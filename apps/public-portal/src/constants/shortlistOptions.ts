export const shortlistOptions = {
  priorities: ['Low', 'Normal', 'High', 'Urgent'],
  reviewStatuses: ['Saved', 'UnderReview', 'FamilyReview', 'NeedMoreInformation', 'InConsideration', 'DecisionPending', 'NotInterested', 'Archived'],
  sorts: ['Custom', 'RecentlyAdded', 'OldestAdded', 'RecentlyUpdated', 'Priority'],
  reminderTypes: ['Review', 'FamilyDiscussion', 'FollowUp', 'Custom'],
} as const;
