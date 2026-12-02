import { requestJson } from '../requestJson';
import type { UploadFile } from '../types/UploadFile';

export const requestForm = <TResponse>(url: string, file: UploadFile, fileName: string, kind?: string) => {
  const body = new FormData();
  body.append('file', file as Blob, fileName);
  if (kind) body.append('kind', kind);
  return requestJson<TResponse>(url, { method: 'POST', body });
};
