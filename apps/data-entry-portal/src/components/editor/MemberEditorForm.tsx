import { FormCard, FormSection } from '@matrimony/ui';
import { fieldKey } from '../../helpers/fieldKey';
import type { MemberEditorFormProps } from '../../types/MemberEditorFormProps';
import { EditorFieldInput } from './EditorFieldInput';

export function MemberEditorForm({ tab, values, editedKeys, onChange }: MemberEditorFormProps) {
  return (
    <FormCard title={tab.name}>
      {tab.sections.map((section) => (
        <FormSection key={section.title} title={section.title}>
          {section.fields.map((field) => (
            <EditorFieldInput
              key={fieldKey(field)}
              field={field}
              value={values[fieldKey(field)] ?? ''}
              isEdited={editedKeys.has(fieldKey(field))}
              onChange={(value) => onChange(fieldKey(field), value)}
            />
          ))}
        </FormSection>
      ))}
    </FormCard>
  );
}
