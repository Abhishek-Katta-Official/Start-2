const time = (date: Date) => date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });

const dayDifference = (date: Date) => Math.round((new Date().setHours(0, 0, 0, 0) - new Date(date).setHours(0, 0, 0, 0)) / 86_400_000);

export function formatWhen(iso: string): string {
  const date = new Date(iso);
  const days = dayDifference(date);
  return days === 0 ? `Today ${time(date)}` : days === 1 ? `Yesterday ${time(date)}` : `${date.toLocaleDateString([], { day: 'numeric', month: 'short' })} ${time(date)}`;
}
