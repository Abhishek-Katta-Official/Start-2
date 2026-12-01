export interface PartnerPreference {
  minAge: number | null;
  maxAge: number | null;
  minHeightCm: number | null;
  maxHeightCm: number | null;
  religions: string[];
  motherTongues: string[];
  cities: string[];
  educations: string[];
  maritalStatuses: string[];
  mustHaves: string[];
}
