export interface ProfileVersion {
  versionNumber: number;
  changeType: string;
  changedSection: string | null;
  changeSummary: string | null;
  changedByUserId: string;
  changedOn: string;
  isPublished: boolean;
  isCurrent: boolean;
}
