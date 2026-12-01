import type { ConfigurationEditor } from '../types/ConfigurationEditor';

export const describeConfigurationState = <TContent>(editor: ConfigurationEditor<TContent>) =>
  editor.isDirty
    ? 'Unsaved changes · save a draft, then publish'
    : editor.document.data?.hasDraft
      ? `Draft saved · version ${editor.document.data.version} is live`
      : editor.document.data
        ? `Published · version ${editor.document.data.version}`
        : 'Not configured yet · defaults apply';
