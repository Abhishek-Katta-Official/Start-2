import { useState } from 'react';

export function usePhotoGallery(count: number) {
  const [openIndex, setOpenIndex] = useState<number | null>(null);
  const step = (offset: number) => setOpenIndex((current) => (current === null ? null : (current + offset + count) % count));
  return {
    openIndex,
    open: (index: number) => setOpenIndex(index),
    close: () => setOpenIndex(null),
    next: () => step(1),
    previous: () => step(-1),
  };
}
