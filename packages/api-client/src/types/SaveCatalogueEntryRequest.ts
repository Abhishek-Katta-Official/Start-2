export interface SaveCatalogueEntryRequest {
  code: string;
  name: string;
  description: string | null;
  displayOrder?: number;
  category?: string;
  isActive: boolean;
}
