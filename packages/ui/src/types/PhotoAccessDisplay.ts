import type { NoticeTone } from './NoticeTone';

export interface PhotoAccessDisplay {
  tone: NoticeTone;
  title: string;
  message: string;
  actionLabel: string | null;
}
