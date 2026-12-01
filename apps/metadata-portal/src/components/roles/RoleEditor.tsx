import { ActionRow, FormCard, FormSection, Notice, SettingsPanel, TextField, ToggleSwitch, describeError, humanize } from '@matrimony/ui';
import { groupPermissions, toggleCode } from '../../helpers/groupPermissions';
import { useRoleEditor } from '../../hooks/useRoleEditor';
import type { RoleEditorProps } from '../../types/RoleEditorProps';

export function RoleEditor({ role, permissions }: RoleEditorProps) {
  const { form, save } = useRoleEditor(role);
  const highPrivilege = permissions.filter((permission) => permission.isHighPrivilege && form.values.codes.includes(permission.code));
  return (
    <FormCard title={role.name} subtitle={`${role.code} · ${role.scopeType} scope${role.isSystemRole ? ' · system role' : ''}`}>
      {save.error && <Notice tone="danger" title={describeError(save.error) ?? ''} />}
      {save.isSuccess && <Notice tone="success" title="Role saved. Users with this role get the new permissions on their next request." />}
      <FormSection title="Role">
        <TextField label="Name" value={form.values.name} onChangeText={form.bind('name')} maxLength={120} isRequired />
        <TextField label="Description" value={form.values.description} onChangeText={form.bind('description')} maxLength={500} />
      </FormSection>
      {!role.isSystemRole && <SettingsPanel title="Status" rows={[{ label: 'Active', description: 'Inactive roles can’t be newly assigned.', control: <ToggleSwitch label="Active" value={form.values.isActive} onChange={form.bind('isActive')} /> }]} />}
      <TextField label={`Permissions · ${form.values.codes.length} of ${permissions.length} selected`} value={form.values.search} onChangeText={form.bind('search')} placeholder="Search permissions" />
      {highPrivilege.length > 0 && <Notice tone="warning" title={`${highPrivilege.length} high-privilege permissions selected`} message={highPrivilege.map((permission) => permission.name).join(', ')} />}
      {groupPermissions(permissions, form.values.search).map((group) => (
        <SettingsPanel
          key={group.module}
          title={humanize(group.module.toLowerCase())}
          rows={group.permissions.map((permission) => ({
            label: `${permission.name}${permission.isHighPrivilege ? ' · high privilege' : ''}`,
            description: `${permission.code} — ${permission.description ?? ''}`,
            control: <ToggleSwitch label={permission.name} value={form.values.codes.includes(permission.code)} onChange={() => form.bind('codes')(toggleCode(form.values.codes, permission.code))} />,
          }))}
        />
      ))}
      <ActionRow actions={[{ label: save.isPending ? 'Saving…' : 'Save role', onPress: () => save.mutate() }]} />
    </FormCard>
  );
}
