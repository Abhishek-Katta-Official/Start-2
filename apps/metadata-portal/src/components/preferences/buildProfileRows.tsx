import { SelectField, TextField, ToggleSwitch, type SettingRow } from '@matrimony/ui';
import { languages } from '../../constants/languages';
import { preferenceOptions } from '../../constants/preferenceOptions';
import { replaceProfile } from '../../mappers/preferenceProfileMapper';
import type { PreferenceProfileEditorProps } from '../../types/PreferenceProfileEditor';
import type { PreferenceProfile } from '../../types/config/PreferenceProfile';

export const buildProfileRows = ({ editor, profileName }: PreferenceProfileEditorProps, profile: PreferenceProfile): SettingRow[] => {
  const update = (patch: Partial<PreferenceProfile>) => editor.setValue(replaceProfile(editor.value, profileName, patch));
  return [
    { label: 'Applies to', isStacked: true, control: <TextField label="Who gets this profile" isLabelHidden value={profile.appliesTo} onChangeText={(appliesTo) => update({ appliesTo })} /> },
    { label: 'Photo visibility', isStacked: true, control: <SelectField label="Who can see photos" isLabelHidden options={preferenceOptions.photoVisibility} selected={[profile.photoVisibility]} onChange={(selected) => update({ photoVisibility: selected[0] ?? profile.photoVisibility })} /> },
    { label: 'Contact details', description: 'When phone and email are shown.', isStacked: true, control: <SelectField label="Show contact details" isLabelHidden options={preferenceOptions.contactVisibility} selected={[profile.contactVisibility]} onChange={(selected) => update({ contactVisibility: selected[0] ?? profile.contactVisibility })} /> },
    { label: 'Notification channels', isStacked: true, control: <SelectField label="Channels" isLabelHidden options={preferenceOptions.channels} selected={profile.channels} onChange={(channels) => update({ channels })} allowsMultiple /> },
    { label: 'Language', isStacked: true, control: <SelectField label="Language" isLabelHidden options={languages} selected={[profile.language]} onChange={(selected) => update({ language: selected[0] ?? profile.language })} /> },
    { label: 'Matchmaker may act for member', control: <ToggleSwitch label="Matchmaker may act for member" value={profile.matchmakerMayAct} onChange={(matchmakerMayAct) => update({ matchmakerMayAct })} /> },
    { label: 'Member may change these settings', control: <ToggleSwitch label="Member may change these settings" value={profile.memberMayChange} onChange={(memberMayChange) => update({ memberMayChange })} /> },
  ];
};
