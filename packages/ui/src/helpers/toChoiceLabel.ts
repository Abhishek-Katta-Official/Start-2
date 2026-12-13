export function toChoiceLabel(choices: Record<string, string>, value: string): string {
  return Object.keys(choices).find((label) => choices[label] === value) ?? Object.keys(choices)[0];
}