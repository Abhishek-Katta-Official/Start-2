export interface EducationSection {
  level: string | null;
  qualification: string | null;
  specialization: string | null;
  institution: string | null;
  university: string | null;
  country: string | null;
  completionYear: number | null;
  isCurrentlyStudying: boolean;
  isPrimary: boolean;
  displayOrder: number;
}
