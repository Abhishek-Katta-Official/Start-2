const currentNames: Record<string, string> = { 'Asia/Calcutta': 'Asia/Kolkata' };

export function readDeviceTimeZone(): string | null {
  const timeZone = Intl.DateTimeFormat().resolvedOptions().timeZone;
  return timeZone ? (currentNames[timeZone] ?? timeZone) : null;
}
