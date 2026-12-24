import { QuietHoursCard } from '@matrimony/ui';
import { listHalfHourTimes } from '../../helpers/listHalfHourTimes';
import { listTimeZones } from '../../helpers/listTimeZones';
import { readDeviceTimeZone } from '../../helpers/readDeviceTimeZone';
import type { QuietHoursSettingsProps } from '../../types/QuietHoursSettingsProps';

export function QuietHoursSettings({ quietHours, savedTimeZone, onChange }: QuietHoursSettingsProps) {
  const deviceTimeZone = readDeviceTimeZone();
  return (
    <QuietHoursCard
      quietHours={quietHours}
      timeOptions={listHalfHourTimes()}
      timeZoneOptions={listTimeZones(savedTimeZone, quietHours.timeZoneId, deviceTimeZone)}
      suggestedTimeZone={deviceTimeZone === quietHours.timeZoneId ? null : deviceTimeZone}
      onChange={onChange}
    />
  );
}
