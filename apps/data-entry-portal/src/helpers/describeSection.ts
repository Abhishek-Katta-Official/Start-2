import { editorTabs } from '../constants/editorTabs';

export const describeSection = (formKey: string) => {
  const source = formKey.split('.')[0];
  return editorTabs.find((tab) => tab.sections.some((section) => section.fields.some((field) => field.source === source)))?.name ?? 'Profile';
};
