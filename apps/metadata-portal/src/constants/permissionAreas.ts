import type { PermissionArea } from '../types/config/PermissionArea';

const staffRoles = ['Matchmaker', 'Branch admin', 'Platform admin'] as const;

export const scopeCycle = ['—', 'Own', 'Branch', '✓'] as const;

export const permissionLegend = '✓ all records · Branch = own branch · Own = assigned members · — no access. Tap a cell to change it.';

export const permissionAreas: readonly PermissionArea[] = [
  {
    key: 'data-entry',
    name: 'Data Entry Portal',
    roles: staffRoles,
    permissions: [
      { key: 'member.register', label: 'Register walk-in member', defaults: ['✓', '✓', '✓'] },
      { key: 'member.edit', label: 'Edit any member field', defaults: ['Own', 'Branch', '✓'] },
      { key: 'member.edit_verified', label: 'Edit verified fields', defaults: ['—', 'Branch', '✓'] },
      { key: 'profile.approve', label: 'Approve profiles', defaults: ['Own', 'Branch', '✓'] },
      { key: 'history.revert', label: 'Revert a change', defaults: ['—', 'Branch', '✓'] },
      { key: 'interest.send_on_behalf', label: 'Send interest for a member', defaults: ['Own', 'Branch', '✓'] },
      { key: 'match.override', label: 'Curate matches', defaults: ['Own', 'Branch', '✓'] },
      { key: 'member.export', label: 'Export members', defaults: ['—', 'Branch', '✓'] },
    ],
  },
  {
    key: 'public',
    name: 'Public Portal',
    roles: ['Guest', 'Free member', 'Paid member'],
    permissions: [
      { key: 'discover.view', label: 'Browse Discover', defaults: ['✓', '✓', '✓'] },
      { key: 'search.basic', label: 'Basic search', defaults: ['—', '✓', '✓'] },
      { key: 'search.advanced', label: 'Advanced search filters', defaults: ['—', '—', '✓'] },
      { key: 'interest.send', label: 'Send interests', defaults: ['—', '✓', '✓'] },
      { key: 'shortlist.use', label: 'Keep a shortlist', defaults: ['—', '✓', '✓'] },
      { key: 'chat.use', label: 'Chat with connections', defaults: ['—', '—', '✓'] },
    ],
  },
  {
    key: 'metadata',
    name: 'Metadata Portal',
    roles: ['Branch admin', 'Platform admin'],
    permissions: [
      { key: 'portal_ui.manage', label: 'Change portal UI', defaults: ['—', '✓'] },
      { key: 'users.manage', label: 'Manage users and roles', defaults: ['Branch', '✓'] },
      { key: 'permissions.manage', label: 'Change permissions', defaults: ['—', '✓'] },
      { key: 'plans.manage', label: 'Edit plans and limits', defaults: ['—', '✓'] },
      { key: 'back_office.decide', label: 'Decide back-office cases', defaults: ['Branch', '✓'] },
      { key: 'audit.view', label: 'View audit and change history', defaults: ['Branch', '✓'] },
    ],
  },
  {
    key: 'api',
    name: 'API & MCP',
    roles: staffRoles,
    permissions: [
      { key: 'api.staff', label: 'Call staff REST endpoints', defaults: ['✓', '✓', '✓'] },
      { key: 'mcp.read', label: 'Use read-only MCP tools', defaults: ['—', '✓', '✓'] },
      { key: 'mcp.write', label: 'Use MCP tools that change data', defaults: ['—', '—', '✓'] },
    ],
  },
];

export const permissionAreaNames = permissionAreas.map((area) => area.name);
