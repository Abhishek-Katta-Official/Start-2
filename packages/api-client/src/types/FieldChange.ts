export interface FieldChange {
  id: string;
  subjectUserId: string;
  area: string;
  field: string;
  oldValue: string | null;
  newValue: string | null;
  changedBy: string;
  changedOn: string;
  status: 'Recorded' | 'Reverted';
  revertedOn: string | null;
}
