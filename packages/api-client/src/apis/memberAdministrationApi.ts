import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import { toQueryString } from '../request/toQueryString';
import type { FieldSettingRequest } from '../types/FieldSettingRequest';
import type { MemberFieldConfiguration } from '../types/MemberFieldConfiguration';
import type { MemberFieldSetting } from '../types/MemberFieldSetting';
import type { MemberNumberSequence } from '../types/MemberNumberSequence';
import type { MemberSource } from '../types/MemberSource';
import type { MemberTag } from '../types/MemberTag';
import type { SaveCatalogueEntryRequest } from '../types/SaveCatalogueEntryRequest';
import type { SaveSequenceRequest } from '../types/SaveSequenceRequest';

const send = (method: string, body: object) => ({ method, body: JSON.stringify(body) });

export const memberAdministrationApi = {
  listSources: () => requestJson<MemberSource[]>(apiUrl('members/sources')),
  createSource: (body: SaveCatalogueEntryRequest) => requestJson<MemberSource>(apiUrl('members/sources'), send('POST', body)),
  updateSource: (sourceId: string, body: SaveCatalogueEntryRequest) => requestJson<MemberSource>(apiUrl(`members/sources/${sourceId}`), send('PATCH', body)),
  listTags: () => requestJson<MemberTag[]>(apiUrl('members/tags')),
  createTag: (body: SaveCatalogueEntryRequest) => requestJson<MemberTag>(apiUrl('members/tags'), send('POST', body)),
  updateTag: (tagId: string, body: SaveCatalogueEntryRequest) => requestJson<MemberTag>(apiUrl(`members/tags/${tagId}`), send('PATCH', body)),
  listSequences: () => requestJson<MemberNumberSequence[]>(apiUrl('members/configuration/number-sequences')),
  createSequence: (body: SaveSequenceRequest) => requestJson<MemberNumberSequence>(apiUrl('members/configuration/number-sequences'), send('POST', body)),
  updateSequence: (sequenceId: string, body: SaveSequenceRequest) => requestJson<MemberNumberSequence>(apiUrl(`members/configuration/number-sequences/${sequenceId}`), send('PUT', body)),
  readFields: (tenantId?: string | null, branchId?: string | null) =>
    requestJson<MemberFieldConfiguration[]>(apiUrl(`members/configuration/fields?${toQueryString({ tenantId, branchId })}`)),
  listFieldSettings: (scope: string, scopeId?: string | null) =>
    requestJson<MemberFieldSetting[]>(apiUrl(`members/configuration/field-settings?${toQueryString({ scope, scopeId })}`)),
  saveFieldSettings: (scope: string, scopeId: string | null, fields: FieldSettingRequest[]) =>
    requestJson<MemberFieldSetting[]>(apiUrl('members/configuration/field-settings'), send('PUT', { scope, scopeId, fields })),
};
