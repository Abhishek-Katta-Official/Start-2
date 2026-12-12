import { DemoApiError } from './DemoApiError';

export function ignoreWhen(statuses: number[]) {
  return (error: unknown) => {
    if (error instanceof DemoApiError && statuses.includes(error.status)) return null;
    throw error;
  };
}
