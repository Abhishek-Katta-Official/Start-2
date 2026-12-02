import { useBureauNames, useFormState } from '@matrimony/ui';
import { fillForm } from '../helpers/fillForm';
import { resolveProfileScopeId } from '../helpers/resolveProfileScopeId';
import { emptyProfileFieldSetting, mapProfileFieldForm, removeOverride, replaceOverride } from '../mappers/profileSettingsMapper';
import { useProfileScopeConfiguration } from './useProfileScopeConfiguration';

export function useProfileFieldSettings() {
  const names = useBureauNames();
  const form = useFormState(emptyProfileFieldSetting);
  const { configuration, change, write } = useProfileScopeConfiguration(form.values.scope, resolveProfileScopeId(form.values, names));
  const overrides = configuration.data?.overrides ?? [];
  return {
    names, form, configuration, change,
    pick: (fieldCode: string) => fillForm(form, mapProfileFieldForm(form.values, overrides.find((setting) => setting.fieldCode === fieldCode), fieldCode)),
    save: () => write(replaceOverride(overrides, form.values)),
    reset: () => write(removeOverride(overrides, form.values.fieldCode)),
  };
}
