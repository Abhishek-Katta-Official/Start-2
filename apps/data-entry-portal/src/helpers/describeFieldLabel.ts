import { humanize } from '@matrimony/ui';
import { editorFields } from '../constants/editorTabs';
import { fieldKey } from './fieldKey';

const labels = new Map(editorFields.map((field) => [fieldKey(field), field.label]));

export const describeFieldLabel = (formKey: string) => labels.get(formKey) ?? humanize(formKey.split('.').pop() ?? formKey);
