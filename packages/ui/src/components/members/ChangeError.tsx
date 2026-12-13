import { Notice } from '../feedback/Notice';
import type { ChangeErrorProps } from '../../types/ChangeErrorProps';

export function ChangeError({ error }: ChangeErrorProps) {
  return error ? <Notice tone="danger" title={error} /> : null;
}
