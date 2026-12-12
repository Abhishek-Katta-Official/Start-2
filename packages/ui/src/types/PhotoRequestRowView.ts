import type { BadgeTone } from './BadgeTone';
import type { ButtonVariant } from './ButtonVariant';
import type { PhotoRequestDecision } from './PhotoRequestDecision';

export interface PhotoRequestRowView {
  title: string;
  subtitle: string;
  badgeLabel: string;
  badgeTone: BadgeTone;
  confirmation: string | null;
  actions: { label: string; decision: PhotoRequestDecision; variant: ButtonVariant }[];
}
