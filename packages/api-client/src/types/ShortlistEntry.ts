export interface ShortlistEntry {
  id: string;
  candidateUserId: string;
  displayName: string;
  initials: string;
  age: number | null;
  city: string | null;
  religion: string | null;
  highestEducation: string | null;
  occupation: string | null;
  note: string | null;
  addedOn: string;
  isAddedOnBehalf: boolean;
}
