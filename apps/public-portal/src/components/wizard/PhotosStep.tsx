import { profilesApi } from '@matrimony/api-client';
import { FormCard, PremiumButton, ProfilePhotosEditor } from '@matrimony/ui';
import { usePhotosStep } from '../../hooks/usePhotosStep';
import type { WizardStepProps } from '../../types/WizardStepProps';

export function PhotosStep({ onSaved }: WizardStepProps) {
  const step = usePhotosStep();
  return (
    <>
      <ProfilePhotosEditor api={profilesApi.mine} cacheKey="me" />
      <FormCard title="Ready to continue?" subtitle={step.hasPhoto ? 'Your profile photo is uploaded.' : 'Upload a profile photo to continue. It is mandatory.'}>
        <PremiumButton label="Continue" onPress={onSaved} isDisabled={!step.hasPhoto} />
      </FormCard>
    </>
  );
}
