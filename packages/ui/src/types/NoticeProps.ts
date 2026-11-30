import type { NoticeTone } from './NoticeTone';

export interface NoticeProps {
  tone: NoticeTone;
  title: string;
  message?: string;
  items?: readonly string[];
}
