import { useBureauNames, useFormState } from '@matrimony/ui';
import { fillForm } from '../helpers/fillForm';
import { resolveScopeId } from '../helpers/resolveScopeId';
import { emptySearchFieldSetting, mapSearchFieldSettingForm, removeSearchOverride, replaceSearchOverride } from '../mappers/searchFieldSettingsMapper';
import { useSearchScopeConfiguration } from './useSearchScopeConfiguration';

export function useSearchFieldSettings() {
  const names = useBureauNames();
  const form = useFormState(emptySearchFieldSetting);
  const { configuration, revisions, change, write } = useSearchScopeConfiguration(form.values.scope, resolveScopeId(form.values, names));
  const overrides = configuration.data?.overrides ?? [];
  return {
    names, form, configuration, revisions, change, overrides,
    current: configuration.data?.fields.find((field) => field.code === form.values.fieldCode),
    pick: (fieldCode: string) => fillForm(form, mapSearchFieldSettingForm(form.values, overrides.find((setting) => setting.fieldCode === fieldCode), fieldCode)),
    save: () => write(replaceSearchOverride(overrides, form.values)),
    reset: () => write(removeSearchOverride(overrides, form.values.fieldCode)),
  };
}
