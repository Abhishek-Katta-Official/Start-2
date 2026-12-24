import type { MatchmakerDeskRecord } from '@matrimony/api-client';
import type { MatchmakerRecords } from './MatchmakerRecords';

export interface MatchmakerRecordCardProps {
  record: MatchmakerDeskRecord;
  records: MatchmakerRecords;
}
