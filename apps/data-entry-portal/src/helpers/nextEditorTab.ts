import { editorTabs } from '../constants/editorTabs';

export const nextEditorTab = (current: string) => {
  const index = editorTabs.findIndex((tab) => tab.name === current);
  return editorTabs[Math.min(index + 1, editorTabs.length - 1)].name;
};
