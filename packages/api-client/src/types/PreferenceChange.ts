export interface PreferenceChange {
  id: string;
  fieldCode: string;
  action: string;
  oldValue: string | null;
  newValue: string | null;
  changeSource: string;
  changedByUserId: string;
  changedOn: string;
  versionNumber: number | null;
  reason: string | null;
  correlationId: string;
}
