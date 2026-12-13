import { useMemberMerge } from '../../hooks/useMemberMerge';
import type { MemberPanelProps } from '../../types/MemberPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { FormCard } from '../layout/FormCard';
import { FormSection } from '../layout/FormSection';
import { Notice } from '../feedback/Notice';
import { TextField } from '../inputs/TextField';
import { ChangeError } from './ChangeError';

export function MemberMergePanel({ details }: MemberPanelProps) {
  const merge = useMemberMerge(details.member.id);
  const preview = merge.preview;
  return (
    <FormCard title={`Merge ${details.member.memberNumber} into another member`} subtitle="Use only for a confirmed duplicate. This member is kept as Merged and resolves to the retained member.">
      <ChangeError error={merge.change.error} />
      <FormSection title="Retained member">
        <TextField label="Retained member number" value={merge.form.values.target} onChangeText={merge.form.bind('target')} isRequired />
        <TextField label="Reason" value={merge.form.values.remarks} onChangeText={merge.form.bind('remarks')} isRequired />
      </FormSection>
      {preview && <Notice tone={preview.canMerge ? 'warning' : 'danger'} title={`${preview.source.memberNumber} → ${preview.target.memberNumber}`} items={[`${preview.linkedUsers} linked users, ${preview.tenantAssociations} bureau associations, ${preview.tags} tags, ${preview.accessGrants} grants, ${preview.consents} consents, ${preview.relationships} relationships move`, ...preview.notes]} />}
      <ActionRow actions={[
        { label: 'Preview merge', onPress: merge.loadPreview, variant: 'secondary' },
        ...(preview?.canMerge ? [{ label: 'Confirm merge', onPress: () => merge.merge(preview.target.id) }] : []),
      ]} />
    </FormCard>
  );
}
