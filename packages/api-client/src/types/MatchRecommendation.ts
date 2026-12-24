export interface MatchRecommendation {
  id: string;
  candidateUserId: string;
  displayName: string;
  initials: string;
  age: number | null;
  city: string | null;
  religion: string | null;
  motherTongue: string | null;
  highestEducation: string | null;
  occupation: string | null;
  maritalStatus: string | null;
  score: number;
  maxScore: number;
  source: 'Engine' | 'Matchmaker';
  matchmakerNote: string | null;
  matchedCriteria: string[];
  missedCriteria: string[];
  verifiedTypes: string[];
  recommendedOn: string;
}
