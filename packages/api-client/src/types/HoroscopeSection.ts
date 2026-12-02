export interface HoroscopeSection {
  isAvailable: boolean;
  birthTime: string | null;
  birthTimeAccuracy: string | null;
  birthPlace: string | null;
  rashi: string | null;
  pada: number | null;
  manglikStatus: string | null;
  notes: string | null;
}
