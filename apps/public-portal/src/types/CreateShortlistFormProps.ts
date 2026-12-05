import type { ShortlistListRequest } from '@matrimony/api-client';

export interface CreateShortlistFormProps {
  onCreate: (body: ShortlistListRequest) => void;
}
