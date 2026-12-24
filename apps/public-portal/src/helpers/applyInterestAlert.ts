export function applyInterestAlert(typeCode: string, refresh: () => void, announceNewInterest: () => void): void {
  if (!typeCode.startsWith('interest.')) return;
  refresh();
  if (typeCode === 'interest.received') announceNewInterest();
}
