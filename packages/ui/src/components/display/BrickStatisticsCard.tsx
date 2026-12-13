import { useBrickStatistics } from '@matrimony/api-client';
import { InfoCard } from './InfoCard';
import type { BrickStatisticsCardProps } from '../../types/BrickStatisticsCardProps';

export function BrickStatisticsCard({ title, description, baseUrl, route, accentColor }: BrickStatisticsCardProps) {
  const { data, isPending, isError } = useBrickStatistics(baseUrl, route);
  const value = isPending ? '...' : isError ? 'Offline' : String(data.totalCount);

  return <InfoCard title={title} value={value} description={description} accentColor={accentColor} />;
}
