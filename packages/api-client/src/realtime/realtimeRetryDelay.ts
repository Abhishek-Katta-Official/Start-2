const scheduleMilliseconds = [0, 2_000, 5_000, 10_000, 30_000];

export function realtimeRetryDelay(retryCount: number, random: () => number = Math.random): number {
  const base = scheduleMilliseconds[Math.min(Math.max(retryCount, 0), scheduleMilliseconds.length - 1)];
  const jitterCap = Math.max(1_000, base * 0.2);
  return base + Math.round(random() * jitterCap);
}
