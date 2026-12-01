import type { EditorSection } from './EditorSection';

export interface EditorTab {
  name: string;
  sections: readonly EditorSection[];
}
