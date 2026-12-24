import { useCallback, useState } from 'react';
import type { LayoutChangeEvent } from 'react-native';
import { toCoveringSquare } from '../helpers/toCoveringSquare';
import type { CoveringSquare } from '../types/CoveringSquare';

export function useCoveringSquare(): CoveringSquare {
  const [size, setSize] = useState({ width: 0, height: 0 });
  const measure = useCallback(({ nativeEvent }: LayoutChangeEvent) => setSize({ width: nativeEvent.layout.width, height: nativeEvent.layout.height }), []);
  return { style: toCoveringSquare(size.width, size.height), measure };
}
