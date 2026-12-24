import type { VerificationStepProps } from '../../types/VerificationStepProps';
import { VerificationAppealForm } from './VerificationAppealForm';
import { VerificationConsentForm } from './VerificationConsentForm';
import { VerificationWithdrawForm } from './VerificationWithdrawForm';

const forms = { consent: VerificationConsentForm, withdraw: VerificationWithdrawForm, appeal: VerificationAppealForm };

export function VerificationStepForm({ check, changes }: VerificationStepProps) {
  const Form = changes.step ? forms[changes.step] : null;
  return Form && <Form check={check} changes={changes} />;
}
