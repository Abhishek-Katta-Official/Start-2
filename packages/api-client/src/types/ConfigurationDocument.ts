export interface ConfigurationDocument<TContent = unknown> {
  area: string;
  key: string;
  published: TContent | null;
  draft: TContent | null;
  version: number;
  hasDraft: boolean;
  publishedOn: string | null;
  draftSavedOn: string | null;
}
