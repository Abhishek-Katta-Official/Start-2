import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import { toQueryString } from '../request/toQueryString';
import type { FieldChange } from '../types/FieldChange';
import type { FieldChangeQuery } from '../types/FieldChangeQuery';

export const historyApi = {
  list: (query: FieldChangeQuery = {}) => requestJson<FieldChange[]>(apiUrl(`admin/history?${toQueryString(query)}`)),
  revert: (id: string) => requestJson<FieldChange>(apiUrl(`admin/history/${id}/revert`), { method: 'POST' }),
};
