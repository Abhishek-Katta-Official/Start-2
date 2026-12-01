import { useState } from 'react';
import { ScreenContainer, SegmentedTabs } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { PermissionAreaPanel } from '../components/permissions/PermissionAreaPanel';
import { permissionAreaNames, permissionAreas } from '../constants/permissionAreas';

function Permissions() {
  const [areaName, setAreaName] = useState(permissionAreaNames[0]);
  const area = permissionAreas.find((item) => item.name === areaName) ?? permissionAreas[0];
  return (
    <>
      <SegmentedTabs tabs={permissionAreaNames} active={areaName} onChange={setAreaName} />
      <PermissionAreaPanel key={area.key} area={area} />
    </>
  );
}

export default function PermissionsScreen() {
  return (
    <ScreenContainer overline="Roles & access" title="Permissions" subtitle="Choose what each role can see and do in every portal. Changes are saved as a draft and audited when published.">
      <RequirePlatformAdmin>
        <Permissions />
      </RequirePlatformAdmin>
    </ScreenContainer>
  );
}
