export const toPrivacyValue = <TValue extends string>(labels: Record<TValue, string>, label: string): TValue =>
  (Object.keys(labels) as TValue[]).find((value) => labels[value] === label) ?? (label as TValue);
