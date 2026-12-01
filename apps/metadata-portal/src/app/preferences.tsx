import { ActionRow, DataTable, Notice, ScreenContainer, SettingsPanel, describeError } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { buildProfileRows } from '../components/preferences/buildProfileRows';
import { configurationFooterActions } from '../helpers/configurationFooterActions';
import { describeConfigurationState } from '../helpers/describeConfigurationState';
import { usePreferencesScreen } from '../hooks/usePreferencesScreen';
import { addProfile, mapProfileRows } from '../mappers/preferenceProfileMapper';

function Preferences() {
  const view = usePreferencesScreen();
  const status = view.editor.document.data?.hasDraft || view.editor.isDirty ? 'Draft' : view.editor.document.data ? 'Published' : 'Default';
  return (
    <ScreenContainer
      overline="User preference settings"
      title="Preferences"
      subtitle="Define preference profiles (privacy, notifications, language) and allocate them to users from the Users screen."
      actions={<ActionRow actions={[{ label: 'New profile', onPress: () => view.editor.setValue(addProfile(view.editor.value)) }]} />}
    >
      {view.editor.actions.error && <Notice tone="danger" title={describeError(view.editor.actions.error) ?? ''} />}
      <SettingsPanel
        title={`Profile: ${view.profile.name}`}
        subtitle={`${describeConfigurationState(view.editor)} · allocated users get these settings`}
        rows={buildProfileRows({ editor: view.editor, profileName: view.profile.name }, view.profile)}
        footer={<ActionRow actions={configurationFooterActions(view.editor)} />}
      />
      <DataTable title="Preference profiles" columns={['Profile', 'Allocated to', 'Users', 'Status']} rows={mapProfileRows(view.editor.value, view.allocations.value, status, view.select)} />
    </ScreenContainer>
  );
}

export default function PreferencesScreen() {
  return (
    <RequirePlatformAdmin>
      <Preferences />
    </RequirePlatformAdmin>
  );
}
