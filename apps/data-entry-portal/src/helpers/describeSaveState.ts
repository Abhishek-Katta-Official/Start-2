import type { MemberEditor } from '../types/MemberEditor';

export const describeSaveState = (editor: MemberEditor) =>
  editor.saving.save.isPending ? 'Saving…' : editor.saving.hasChanges ? 'You have unsaved changes on this record.' : editor.saving.save.isSuccess ? 'All changes saved.' : null;
