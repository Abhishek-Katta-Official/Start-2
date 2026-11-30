import type { BasicSection } from './BasicSection';
import type { CareerSection } from './CareerSection';
import type { ContactSection } from './ContactSection';
import type { FamilySection } from './FamilySection';
import type { LifestyleSection } from './LifestyleSection';
import type { PersonalSection } from './PersonalSection';

export interface MyProfile {
  id: string;
  status: 'Draft' | 'Submitted' | 'Published' | 'Rejected' | 'Suspended';
  completionPercent: number;
  completedSections: string[];
  missingFields: string[];
  rejectionReason: string | null;
  submittedOn: string | null;
  reviewedOn: string | null;
  basic: BasicSection;
  personal: PersonalSection;
  family: FamilySection;
  career: CareerSection;
  lifestyle: LifestyleSection;
  contact: ContactSection;
}
