import type { ActionItem } from '@matrimony/ui';
import { nextEditorTab } from '../helpers/nextEditorTab';
import type { MemberEditor } from '../types/MemberEditor';

export function useEditorActions(editor: MemberEditor): ActionItem[] {
  const save = () => editor.saving.save.mutate();
  const saveAndNext = () => editor.saving.save.mutate(undefined, { onSuccess: () => editor.setTab(nextEditorTab(editor.tab)) });
  return [
    { label: 'Save changes', onPress: save },
    { label: 'Save and next', onPress: saveAndNext },
    { label: 'Discard', onPress: editor.form.reset },
  ];
}
