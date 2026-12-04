import { preferencesApi, profilesApi, searchApi } from '@matrimony/api-client';
import { ActionRow, CandidateSearchPanel, Notice, PreferenceManagementPanel, ProfileManagementPanel, SegmentedTabs, describeError } from '@matrimony/ui';
import { candidateSearchTab, editorTabNames, preferenceManagementTab, profileManagementTab } from '../../constants/editorTabNames';
import { editorTabs } from '../../constants/editorTabs';
import { describeSaveState } from '../../helpers/describeSaveState';
import { listEditedKeys } from '../../helpers/listEditedKeys';
import type { EditorBodyProps } from '../../types/EditorBodyProps';
import { MemberEditorForm } from './MemberEditorForm';

export function EditorBody({ userId, editor, history, actions }: EditorBodyProps) {
  const saveState = describeSaveState(editor);
  return (
    <>
      <SegmentedTabs tabs={editorTabNames} active={editor.tab} onChange={editor.setTab} />
      {editor.saving.save.error && <Notice tone="danger" title={describeError(editor.saving.save.error) ?? ''} />}
      {saveState && <Notice tone={editor.saving.hasChanges ? 'warning' : 'success'} title={saveState} />}
      {editor.tab === profileManagementTab ? (
        <ProfileManagementPanel api={profilesApi.forMember(userId)} cacheKey={userId} canRestoreArchived />
      ) : editor.tab === preferenceManagementTab ? (
        <PreferenceManagementPanel api={preferencesApi.forMember(userId)} cacheKey={userId} />
      ) : editor.tab === candidateSearchTab ? (
        <CandidateSearchPanel api={searchApi.forMember(userId)} cacheKey={`member-${userId}`} />
      ) : (
        <>
          <MemberEditorForm
            tab={editorTabs.find((tab) => tab.name === editor.tab) ?? editorTabs[0]}
            values={editor.form.values}
            editedKeys={listEditedKeys(editor.original, editor.form.values, history)}
            onChange={editor.form.setField}
          />
          <ActionRow actions={actions} />
        </>
      )}
    </>
  );
}
