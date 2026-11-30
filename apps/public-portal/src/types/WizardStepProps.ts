import type { MyProfile } from '@matrimony/api-client';

export interface WizardStepProps {
  profile: MyProfile | null;
  onSaved: () => void;
}
