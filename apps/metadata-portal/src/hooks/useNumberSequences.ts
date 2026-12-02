import { useQuery } from '@tanstack/react-query';
import { memberAdministrationApi, memberKeys, type MemberNumberSequence } from '@matrimony/api-client';
import { useBureauNames, useFormState, useMemberChange } from '@matrimony/ui';
import { fillForm } from '../helpers/fillForm';
import { emptySequence, mapSequenceForm, mapSequenceRequest } from '../mappers/memberSettingsMapper';

export function useNumberSequences() {
  const sequences = useQuery({ queryKey: memberKeys.administration('sequences'), queryFn: memberAdministrationApi.listSequences });
  const names = useBureauNames();
  const form = useFormState(emptySequence);
  const change = useMemberChange();
  const select = (sequence: MemberNumberSequence) => fillForm(form, mapSequenceForm(sequence, names));
  return {
    sequences, names, form, change, select,
    save: () => change.run(() => (form.values.id ? memberAdministrationApi.updateSequence(form.values.id, mapSequenceRequest(form.values, names)) : memberAdministrationApi.createSequence(mapSequenceRequest(form.values, names)))),
  };
}
