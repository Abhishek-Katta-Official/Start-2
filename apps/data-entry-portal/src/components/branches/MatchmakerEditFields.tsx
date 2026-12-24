import { PremiumButton } from '@matrimony/ui';
import type { MatchmakerEditFieldsProps } from '../../types/MatchmakerEditFieldsProps';
import { MatchmakerProfileFields } from './MatchmakerProfileFields';

export function MatchmakerEditFields({ card, isBusy }: MatchmakerEditFieldsProps) {
  return (
    <>
      <MatchmakerProfileFields form={card.form} />
      <PremiumButton label="Save matchmaker" variant="primary" isDisabled={isBusy} onPress={card.save} />
      <PremiumButton label="Cancel" variant="ghost" onPress={card.close} />
    </>
  );
}
