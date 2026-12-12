export interface ConsentPurpose {
  code: string;
  name: string;
  description: string;
  category: string;
  isRequired: boolean;
  textVersion: number;
  wording: string | null;
  allowedChannels: string[];
  validityDays: number | null;
}
