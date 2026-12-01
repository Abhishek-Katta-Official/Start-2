import { ApiError } from '../ApiError';
import type { ProblemBody } from '../types/ProblemBody';

export async function toApiError(response: Response): Promise<ApiError> {
  const problem = (await response.json().catch(() => ({}))) as ProblemBody;
  const fallback = response.status === 403 ? 'You do not have access to this.' : `Request failed with status ${response.status}`;
  return new ApiError(response.status, problem.code ?? `http.${response.status}`, problem.title ?? fallback, problem.details ?? []);
}
