import type { NavigationItem } from '../types/NavigationItem';
import { toMonogram } from './toMonogram';

const candidatesOf = (label: string) => [toMonogram(label), ...[...label.replace(/\s/g, '').slice(1)].map((letter) => `${label[0]}${letter}`.toUpperCase())];

const pickUnused = (taken: ReadonlyMap<string, string>, item: NavigationItem) =>
  candidatesOf(item.label).find((candidate) => ![...taken.values()].includes(candidate)) ?? toMonogram(item.label);

export const assignMonograms = (items: readonly NavigationItem[]) =>
  items.reduce((taken, item) => new Map(taken).set(item.path, pickUnused(taken, item)), new Map<string, string>());
