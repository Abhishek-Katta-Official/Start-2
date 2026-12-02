import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ActionRow, ChangeTimeline, ScreenContainer } from '@matrimony/ui';
import { useEditorActions } from '../../hooks/useEditorActions';
import { useMemberEditor } from '../../hooks/useMemberEditor';
import { useMemberHeader } from '../../hooks/useMemberHeader';
import { useMemberHistory } from '../../hooks/useMemberHistory';
import { mapTimeline } from '../../mappers/historyTimelineMapper';
import type { MemberEditorScreenProps } from '../../types/MemberEditorScreenProps';
import { EditorBody } from './EditorBody';

export function MemberEditorScreen({ userId }: MemberEditorScreenProps) {
  const editor = useMemberEditor(userId);
  const header = useMemberHeader(userId, editor.record.profile.data);
  const history = useMemberHistory(userId);
  const actions = useEditorActions(editor);
  return (
    <ScreenContainer
      overline={header.overline}
      title={header.title}
      subtitle="Staff can edit every section. Each saved change records who made it, when, and the old value."
      actions={<ActionRow actions={actions} />}
      aside={<ChangeTimeline title="Change history" items={mapTimeline(history.data, header.actorContext)} />}
    >
      {editor.record.isPending ? <ActivityIndicator color={colors.primary} /> : <EditorBody userId={userId} editor={editor} history={history.data} actions={actions} />}
    </ScreenContainer>
  );
}
