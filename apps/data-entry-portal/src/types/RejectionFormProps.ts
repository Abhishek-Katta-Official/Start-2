import type { Rejection } from './Rejection';

export interface RejectionFormProps {
  rejection: Rejection;
  onSubmit: () => void;
}
