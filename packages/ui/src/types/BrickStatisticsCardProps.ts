import type { BrickRoute } from '@matrimony/api-client';

export interface BrickStatisticsCardProps {
  title: string;
  description: string;
  baseUrl: string;
  route: BrickRoute;
  accentColor?: string;
}
