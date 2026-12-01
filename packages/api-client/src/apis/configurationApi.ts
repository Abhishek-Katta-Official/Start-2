import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { ConfigurationDocument } from '../types/ConfigurationDocument';
import type { PublishedConfiguration } from '../types/PublishedConfiguration';

const documentPath = (area: string, key: string) => `admin/configuration/${area}/${key}`;

export const configurationApi = {
  list: () => requestJson<ConfigurationDocument[]>(apiUrl('admin/configuration')),
  read: <TContent>(area: string, key: string) => requestJson<ConfigurationDocument<TContent>>(apiUrl(documentPath(area, key))),
  saveDraft: <TContent>(area: string, key: string, content: TContent) =>
    requestJson<ConfigurationDocument<TContent>>(apiUrl(documentPath(area, key)), { method: 'PUT', body: JSON.stringify({ content }) }),
  publish: (area: string, key: string) => requestJson<ConfigurationDocument>(apiUrl(`${documentPath(area, key)}/publish`), { method: 'POST' }),
  discard: (area: string, key: string) => requestJson<ConfigurationDocument>(apiUrl(`${documentPath(area, key)}/discard`), { method: 'POST' }),
  readPublishedPortalUi: <TContent>(portal: string) => requestJson<PublishedConfiguration<TContent>>(apiUrl(`admin/portal-ui/${portal}`)),
};
