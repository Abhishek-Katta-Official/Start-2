import type { ConfigurationEditor } from './ConfigurationEditor';
import type { PreferenceProfiles } from './config/PreferenceProfiles';

export interface PreferenceProfileEditorProps {
  editor: ConfigurationEditor<PreferenceProfiles>;
  profileName: string;
}
