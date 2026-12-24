import { matchmakerRecordsApi } from '@matrimony/api-client';
import { useFormState } from '@matrimony/ui';
import { emptyMatchmakerForm, listMatchmakerCandidates, mapCreateMatchmakerRequest } from '../mappers/matchmakerFormMapper';
import type { NewMatchmakerFormProps } from '../types/NewMatchmakerFormProps';

export function useNewMatchmaker({ detail, records }: NewMatchmakerFormProps) {
  const form = useFormState(emptyMatchmakerForm);
  const candidates = listMatchmakerCandidates(detail.staff, records.list.data ?? []);
  const person = candidates.find((candidate) => candidate.displayName === form.values.person);
  const choose = (name: string) => [form.bind('person')(name), form.bind('displayName')(name)];
  return { form, candidates, choose, isReady: Boolean(person) && !records.change.isPending, add: () => records.change.mutate(() => matchmakerRecordsApi.create(mapCreateMatchmakerRequest(form.values, detail.branch.id, person!.userId))) };
}
