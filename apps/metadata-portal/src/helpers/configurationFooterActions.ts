import type { ActionItem } from '@matrimony/ui';
import type { ConfigurationEditor } from '../types/ConfigurationEditor';

export const configurationFooterActions = <TContent>(editor: ConfigurationEditor<TContent>): ActionItem[] => [
  { label: 'Save draft', onPress: () => editor.actions.saveDraft.mutate(editor.value) },
  { label: 'Publish', onPress: () => editor.actions.saveDraft.mutate(editor.value, { onSuccess: () => editor.actions.publish.mutate() }) },
  { label: 'Discard draft', onPress: () => editor.actions.discard.mutate(), variant: 'ghost' },
];
