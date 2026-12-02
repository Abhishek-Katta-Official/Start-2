import { toApiError } from './toApiError';
import { sendWithRefresh } from './sendWithRefresh';

export async function readProtectedFile(url: string): Promise<string> {
  const response = await sendWithRefresh(url, { headers: { Accept: '*/*' } });
  if (!response.ok) throw await toApiError(response);
  const blob = await response.blob();
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onload = () => resolve(String(reader.result));
    reader.onerror = () => reject(reader.error);
    reader.readAsDataURL(blob);
  });
}
