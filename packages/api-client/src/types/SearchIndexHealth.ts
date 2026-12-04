export interface SearchIndexHealth {
  documentCount: number;
  discoverableCount: number;
  lastIndexedOn: string | null;
  oldestIndexedOn: string | null;
  projectionVersion: number;
}
