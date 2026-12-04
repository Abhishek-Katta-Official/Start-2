import { useBureauNames, useFormState } from '@matrimony/ui';
import { fillForm } from '../helpers/fillForm';
import { resolveScopeId } from '../helpers/resolveScopeId';
import { emptyPreferenceFieldSetting, mapPreferenceFieldSettingForm, removePreferenceOverride, replacePreferenceOverride } from '../mappers/preferenceFieldSettingsMapper';
import { usePreferenceScopeConfiguration } from './usePreferenceScopeConfiguration';

export function usePreferenceFieldSettings() {
  const names = useBureauNames();
  const form = useFormState(emptyPreferenceFieldSetting);
  const { configuration, change, write } = usePreferenceScopeConfiguration(form.values.scope, resolveScopeId(form.values, names));
  const overrides = configuration.data?.overrides ?? [];
  return {
    names, form, configuration, change,
    inherited: configuration.data?.inherited.find((field) => field.code === form.values.fieldCode),
    pick: (fieldCode: string) => fillForm(form, mapPreferenceFieldSettingForm(form.values, overrides.find((setting) => setting.fieldCode === fieldCode), fieldCode)),
    save: () => write(replacePreferenceOverride(overrides, form.values), form.values.summary),
    reset: () => write(removePreferenceOverride(overrides, form.values.fieldCode), `Reset ${form.values.fieldCode}`),
  };
}
