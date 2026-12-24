import type { InterestStanding } from './InterestStanding';

export interface SearchCandidate {
  candidateUserId: string;
  profileId: string | null;
  profileNumber: string;
  displayName: string;
  initials: string;
  age: number | null;
  heightCm: number | null;
  maritalStatus: string | null;
  city: string | null;
  state: string | null;
  country: string | null;
  religion: string | null;
  motherTongue: string | null;
  education: string | null;
  occupation: string | null;
  hasPhoto: boolean;
  completionPercent: number;
  compatibilityScore: number | null;
  matchedCriteria: string[];
  lastUpdatedOn: string;
  joinedOn: string;
  profileStatus: string | null;
  memberStatus: string | null;
  isContacted: boolean;
  interestStatus: InterestStanding | null;
  verifiedTypes: string[] | null;
  activityBand: 'ActiveThisWeek' | 'ActiveThisMonth' | null;
}
