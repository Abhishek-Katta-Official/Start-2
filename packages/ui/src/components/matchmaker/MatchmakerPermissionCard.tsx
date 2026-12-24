import { useState } from 'react';
import { shortDate } from '../../formatting/shortDate';
import { describePermissionRecord } from '../../mappers/matchmakerMapper';
import type { MatchmakerPermissionCardProps } from '../../types/MatchmakerPermissionCardProps';
import { ActionRow } from '../actions/ActionRow';
import { PremiumButton } from '../actions/PremiumButton';
import { Notice } from '../feedback/Notice';
import { FormCard } from '../layout/FormCard';
import { MatchmakerActionChoices } from './MatchmakerActionChoices';
import { MatchmakerDaysField } from './MatchmakerDaysField';

export function MatchmakerPermissionCard({ service, changes }: MatchmakerPermissionCardProps) {
  const permission = service.permission;
  const [selected, setSelected] = useState<string[]>(permission?.actions ?? []);
  const [days, setDays] = useState(service.dayOptions.includes(90) ? 90 : service.dayOptions[0]);
  return (
    <FormCard title="What they may do for you" subtitle="Nothing is allowed until you say so. You can change or withdraw this at any time.">
      {permission ? <Notice tone="success" title={`Allowed until ${shortDate(permission.expiresOn)}`} message={describePermissionRecord(permission)} /> : <Notice tone="info" title="You have not given permission" />}
      <MatchmakerActionChoices actions={service.actions} selected={selected} onChange={setSelected} />
      <MatchmakerDaysField options={service.dayOptions} days={days} onChange={setDays} />
      <PremiumButton label="Save" variant="gold" isDisabled={changes.isBusy || selected.length === 0} onPress={() => changes.savePermission({ actions: selected, days })} />
      {permission && <ActionRow actions={[{ label: 'Withdraw permission', onPress: changes.withdrawPermission, variant: 'ghost' }]} />}
    </FormCard>
  );
}
