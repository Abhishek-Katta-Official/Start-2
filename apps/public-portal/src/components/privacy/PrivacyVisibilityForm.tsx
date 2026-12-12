import { FormCard, Notice, PremiumButton, ResponsiveGrid, useFormState } from '@matrimony/ui';
import { privacyChoiceGroups } from '../../constants/privacyChoiceGroups';
import { isPrivacyFormChanged } from '../../helpers/isPrivacyFormChanged';
import { mapPrivacyForm, mapPrivacyRequest } from '../../mappers/privacyCentreMapper';
import { PrivacyChoiceGroup } from './PrivacyChoiceGroup';
import type { PrivacyVisibilityFormProps } from '../../types/PrivacyVisibilityFormProps';

export function PrivacyVisibilityForm({ preferences, isSaving, onSave }: PrivacyVisibilityFormProps) {
  const form = useFormState(mapPrivacyForm(preferences));
  const isChanged = isPrivacyFormChanged(form.values, mapPrivacyForm(preferences));
  return (
    <FormCard title="Visibility" subtitle="Choose who can find you and what they can see.">
      <ResponsiveGrid>
        {privacyChoiceGroups.map((group) => (
          <PrivacyChoiceGroup key={group.field} group={group} value={form.values[group.field]} onChange={form.bind(group.field)} />
        ))}
      </ResponsiveGrid>
      {isChanged && <Notice tone="warning" title="You have unsaved changes" message="Save to apply them. Leaving this screen discards them." />}
      <PremiumButton label={isSaving ? 'Saving…' : 'Save privacy settings'} onPress={() => isSaving || onSave(mapPrivacyRequest(form.values, preferences.version))} />
    </FormCard>
  );
}
