export interface ProfileSearchRequest {
  gender?: string;
  minAge?: number;
  maxAge?: number;
  minHeightCm?: number;
  maxHeightCm?: number;
  religions?: string[];
  motherTongues?: string[];
  cities?: string[];
  educations?: string[];
  maritalStatuses?: string[];
  rankReligions?: string[];
  rankCities?: string[];
  rankEducations?: string[];
  rankMotherTongues?: string[];
  page?: number;
  pageSize?: number;
  text?: string;
  ownerUserIds?: string[];
  isPublishedOnly?: boolean;
}
