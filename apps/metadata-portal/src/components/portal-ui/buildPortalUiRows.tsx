import type { PortalUiSettings } from '@matrimony/api-client';
import { portalThemes } from '@matrimony/config';
import { SelectField, StatusPill, TextField, ToggleSwitch, type SettingRow } from '@matrimony/ui';
import { languages } from '../../constants/languages';
import type { ConfigurationEditor } from '../../types/ConfigurationEditor';
import type { ManagedPortal } from '../../types/config/ManagedPortal';

export const buildPortalUiRows = (portal: ManagedPortal, editor: ConfigurationEditor<PortalUiSettings>): SettingRow[] => {
  const update = (patch: Partial<PortalUiSettings>) => editor.setValue({ ...editor.value, ...patch });
  return [
    { label: 'Theme', description: 'Colors, fonts and density from the design tokens.', control: <StatusPill label={portalThemes[portal.themeKey].label} /> },
    {
      label: 'Navigation',
      description: 'Tabs shown in this portal. Tap a tab to hide or show it.',
      isStacked: true,
      control: <SelectField label="Visible tabs" isLabelHidden options={portal.navigation} selected={portal.navigation.filter((tab) => !editor.value.hiddenTabs.includes(tab))} onChange={(visible) => update({ hiddenTabs: portal.navigation.filter((tab) => !visible.includes(tab)) })} allowsMultiple />,
    },
    ...(portal.hasBanner ? [{ label: 'Discover banner', description: 'Headline on the home screen.', isStacked: true, control: <TextField label="Banner text" isLabelHidden value={editor.value.banner} onChangeText={(banner) => update({ banner })} /> }] : []),
    { label: 'Maintenance notice', description: 'Shown at the top of every screen while switched on.', control: <ToggleSwitch label="Maintenance notice" value={editor.value.isMaintenanceOn} onChange={(isMaintenanceOn) => update({ isMaintenanceOn })} /> },
    ...(editor.value.isMaintenanceOn ? [{ label: 'Notice text', isStacked: true, control: <TextField label="Notice" isLabelHidden value={editor.value.maintenanceNotice} onChangeText={(maintenanceNotice) => update({ maintenanceNotice })} /> }] : []),
    { label: 'Default language', isStacked: true, control: <SelectField label="Language" isLabelHidden options={languages} selected={[editor.value.defaultLanguage]} onChange={(selected) => update({ defaultLanguage: selected[0] ?? 'English' })} /> },
  ];
};
