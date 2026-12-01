import { colors } from '@matrimony/config';

export const scopeColor = (value: string) => (value === '✓' ? colors.success : value === '—' ? colors.mutedText : colors.warning);
