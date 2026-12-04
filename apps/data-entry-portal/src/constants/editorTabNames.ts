import { editorTabs } from './editorTabs';

export const profileManagementTab = 'Photos, versions & status';

export const preferenceManagementTab = 'Preferences & versions';

export const editorTabNames = [...editorTabs.map((tab) => tab.name), profileManagementTab, preferenceManagementTab];
