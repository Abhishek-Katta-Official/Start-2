import type { ProfileSummaryCardProps } from './ProfileSummaryCardProps';

export interface ProfileTileCardProps extends ProfileSummaryCardProps {
  footer?: ProfileSummaryCardProps['children'];
}
