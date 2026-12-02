import { memberAdministrationApi } from '@matrimony/api-client';
import { useBureauNames, useFormState, useMemberChange } from '@matrimony/ui';
import { fillForm } from '../helpers/fillForm';
import { emptyFieldSetting, mapFieldForm, mapFieldSettingsRequest, resolveScopeId } from '../mappers/memberSettingsMapper';
import { useFieldSettingQueries } from './useFieldSettingQueries';

export function useFieldConfiguration() {
  const names = useBureauNames();
  const form = useFormState(emptyFieldSetting);
  const scopeId = resolveScopeId(form.values, names);
  const { settings, effective } = useFieldSettingQueries(form.values.scope, scopeId, names);
  const change = useMemberChange();
  return {
    names, form, settings, effective, change,
    pick: (propertyName: string) => fillForm(form, mapFieldForm(form.values, settings.data?.find((setting) => setting.propertyName === propertyName), propertyName)),
    save: () => change.run(() => memberAdministrationApi.saveFieldSettings(form.values.scope, scopeId, mapFieldSettingsRequest(settings.data ?? [], form.values))),
  };
}
