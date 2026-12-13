import { mapActivityBandLabel } from '../../mappers/activityBandMapper';
import type { ActivityChipProps } from '../../types/ActivityChipProps';
import { StatusBadge } from '../feedback/StatusBadge';

export function ActivityChip({ band }: ActivityChipProps) {
  return <StatusBadge label={mapActivityBandLabel(band)} tone="verified" />;
}
