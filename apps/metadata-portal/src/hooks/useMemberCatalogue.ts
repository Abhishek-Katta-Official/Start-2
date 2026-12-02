import { useQuery } from '@tanstack/react-query';
import { memberAdministrationApi, memberKeys, type MemberSource, type MemberTag } from '@matrimony/api-client';
import { useFormState, useMemberChange } from '@matrimony/ui';
import { fillForm } from '../helpers/fillForm';
import { emptyCatalogueEntry, mapEntryForm, mapEntryRequest } from '../mappers/memberSettingsMapper';

const operations = {
  sources: { list: memberAdministrationApi.listSources, create: memberAdministrationApi.createSource, update: memberAdministrationApi.updateSource },
  tags: { list: memberAdministrationApi.listTags, create: memberAdministrationApi.createTag, update: memberAdministrationApi.updateTag },
};

export function useMemberCatalogue(kind: 'sources' | 'tags') {
  const entries = useQuery<(MemberSource | MemberTag)[]>({ queryKey: memberKeys.administration(kind), queryFn: operations[kind].list });
  const form = useFormState(emptyCatalogueEntry);
  const change = useMemberChange();
  const select = (entry: MemberSource | MemberTag) => fillForm(form, mapEntryForm(entry));
  const save = () => change.run(() => (form.values.id ? operations[kind].update(form.values.id, mapEntryRequest(form.values)) : operations[kind].create(mapEntryRequest(form.values))));
  return { entries, form, change, select, save, reset: () => fillForm(form, emptyCatalogueEntry) };
}
