import type { UserAccount } from '@matrimony/api-client';
import { ChoiceChips, ToggleSwitch, type SettingRow } from '@matrimony/ui';
import { userRoles } from '../../constants/userTabs';
import type { UsersScreen } from '../../types/UsersScreen';

export const buildUserRows = (view: UsersScreen, user: UserAccount): SettingRow[] => [
  { label: 'Role', isStacked: true, control: <ChoiceChips label="Role" options={userRoles} selected={[user.role]} onChange={(selected) => selected[0] && view.administration.changeRole.mutate({ userId: user.id, role: selected[0] })} /> },
  { label: 'Can sign in', description: 'Locked users are refused at their next sign-in.', control: <ToggleSwitch label="Can sign in" value={user.status === 'Active'} onChange={(isActive) => view.administration.changeStatus.mutate({ userId: user.id, status: isActive ? 'Active' : 'Locked' })} /> },
  {
    label: 'Preference profile',
    isStacked: true,
    control: <ChoiceChips label="Profile" options={view.profiles.value.profiles.map((profile) => profile.name)} selected={view.allocations.value.allocations[user.id] ? [view.allocations.value.allocations[user.id]] : []} onChange={(selected) => view.allocations.setValue({ allocations: { ...view.allocations.value.allocations, [user.id]: selected[0] ?? '' } })} />,
  },
];
