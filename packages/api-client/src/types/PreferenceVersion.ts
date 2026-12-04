export interface PreferenceVersion {
  versionNumber: number;
  changeType: string;
  changeSummary: string | null;
  status: string;
  publishedOn: string;
  publishedByUserId: string;
  criteriaCount: number;
  isCurrent: boolean;
}
