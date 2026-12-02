import { mapEducationForm, mapEducationRequest } from '../mappers/educationFormMapper';
import type { EducationFormProps } from '../types/EducationFormProps';
import { useFormState } from './useFormState';

export function useEducationForm({ management, record, nextOrder, onDone }: EducationFormProps) {
  const form = useFormState(mapEducationForm(record, nextOrder));
  const { api, run } = management;
  return {
    form,
    save: () => run(() => (record ? api.updateEducation(record.id, mapEducationRequest(form.values)) : api.addEducation(mapEducationRequest(form.values))).then(onDone)),
    remove: () => record && run(() => api.removeEducation(record.id).then(onDone)),
  };
}
