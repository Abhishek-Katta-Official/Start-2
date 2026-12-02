import type { OnboardingCase, OnboardingStep } from '@matrimony/api-client';
import { humanize } from '../formatting/humanize';
import { shortDate } from '../formatting/shortDate';
import type { DataTableRow } from '../types/DataTableRow';

export const onboardingStepColumns = ['Step', 'Required', 'Guidance', 'Done', 'Status'] as const;

export const mapOnboardingStepRows = (steps: readonly OnboardingStep[], onOpen?: (code: string) => void): DataTableRow[] =>
  steps.map((step) => ({ key: step.code, cells: [step.label, step.isRequired ? 'Required' : 'Optional', step.overrideReason ? `Overridden: ${step.overrideReason}` : step.guidance, step.completedOn ? shortDate(step.completedOn) : '—', step.status], onPress: onOpen ? () => onOpen(step.code) : undefined }));

export const onboardingHistoryColumns = ['When', 'From', 'To', 'Reason'] as const;

export const mapOnboardingHistoryRows = (onboarding: OnboardingCase): DataTableRow[] =>
  onboarding.transitions.map((transition, index) => ({ key: `${transition.occurredOn}-${index}`, cells: [shortDate(transition.occurredOn), humanize(transition.fromStatus), humanize(transition.toStatus), transition.reason ?? '—'] }));
