export interface PreferenceCriterionInput {
  id?: string | null;
  fieldCode: string;
  matchMode?: string;
  operator?: string;
  values?: string[];
  minimum?: number | null;
  maximum?: number | null;
  unit?: string | null;
  weight?: number | null;
  priority?: number;
  isEnabled?: boolean;
  isNegotiable?: boolean;
  isNoPreference?: boolean;
  notes?: string | null;
}
