export interface PublishedConfiguration<TContent = unknown> {
  key: string;
  version: number;
  content: TContent;
}
