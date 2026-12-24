import { useEffect, useRef, useState } from 'react';

export function useThrottledText(text: string, intervalMilliseconds: number): string {
  const [shown, setShown] = useState('');
  const nextOn = useRef(0);
  useEffect(() => {
    const show = () => ((nextOn.current = Date.now() + intervalMilliseconds), setShown(text));
    const timer = setTimeout(show, Math.max(0, nextOn.current - Date.now()));
    return () => clearTimeout(timer);
  }, [text, intervalMilliseconds]);
  return shown;
}
