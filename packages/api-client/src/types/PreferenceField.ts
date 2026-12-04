export interface PreferenceField {
  code: string;
  section: string;
  label: string;
  helpText: string;
  placeholder: string | null;
  dataType: string;
  displayOrder: number;
  visible: boolean;
  enabled: boolean;
  required: boolean;
  searchable: boolean;
  scorable: boolean;
  isSensitive: boolean;
  isSystem: boolean;
  modes: string[];
  operators: string[];
  defaultMode: string;
  defaultWeight: number | null;
  minValue: number | null;
  maxValue: number | null;
  options: string[];
  suggestions: string[];
  units: string[];
  parentCode: string | null;
  unknownPolicy: string;
  isLockedOff: boolean;
}
