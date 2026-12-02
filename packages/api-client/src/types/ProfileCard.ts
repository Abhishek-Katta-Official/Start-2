export interface ProfileCard {
  id: string;
  ownerUserId: string;
  displayName: string;
  initials: string;
  age: number | null;
  gender: string | null;
  heightCm: number | null;
  city: string | null;
  state: string | null;
  religion: string | null;
  community: string | null;
  motherTongue: string | null;
  highestEducation: string | null;
  occupation: string | null;
  maritalStatus: string | null;
  status: string;
  completionPercent: number;
  submittedOn: string | null;
  matchScore: number | null;
  matchedCriteria: string[];
  profileNumber?: string | null;
  qualityScore?: number | null;
}
