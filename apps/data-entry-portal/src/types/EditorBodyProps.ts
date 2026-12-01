import type { FieldChange } from '@matrimony/api-client';
import type { ActionItem } from '@matrimony/ui';
import type { MemberEditor } from './MemberEditor';

export interface EditorBodyProps {
  editor: MemberEditor;
  history: FieldChange[] | undefined;
  actions: ActionItem[];
}
