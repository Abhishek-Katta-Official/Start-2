export interface ShortlistNote {
  id: string;
  shortlistItemId: string;
  text: string;
  isByOwner: boolean;
  writtenOn: string;
  editedOn: string | null;
}
