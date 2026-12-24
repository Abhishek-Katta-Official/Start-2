import type { MatchmakerService } from '@matrimony/api-client';
import type { MatchmakerServicePanelProps } from './MatchmakerServicePanelProps';

export interface MatchmakerServiceContentProps extends MatchmakerServicePanelProps {
  service: MatchmakerService;
}
