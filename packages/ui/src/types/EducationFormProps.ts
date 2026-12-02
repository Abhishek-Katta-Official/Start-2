import type { EducationRecord } from '@matrimony/api-client';
import type { ProfileManagement } from './ProfileManagement';

export interface EducationFormProps {
  management: ProfileManagement;
  record: EducationRecord | null;
  nextOrder: number;
  onDone: () => void;
}
