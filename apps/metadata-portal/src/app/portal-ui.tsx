import { useState } from 'react';
import { ResponsiveGrid, ScreenContainer, SegmentedTabs, ThemeCard } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { PortalUiPanel } from '../components/portal-ui/PortalUiPanel';
import { managedPortalNames, managedPortals } from '../constants/managedPortals';
import { mapThemeCards } from '../mappers/themeCardMapper';

function PortalUiControl() {
  const [portalName, setPortalName] = useState(managedPortalNames[0]);
  const portal = managedPortals.find((item) => item.name === portalName) ?? managedPortals[0];
  return (
    <>
      <SegmentedTabs tabs={managedPortalNames} active={portalName} onChange={setPortalName} />
      <ResponsiveGrid>
        {mapThemeCards(portalName).map(({ key, ...card }) => <ThemeCard key={key} {...card} />)}
      </ResponsiveGrid>
      <PortalUiPanel key={portal.key} portal={portal} />
    </>
  );
}

export default function PortalUiScreen() {
  return (
    <ScreenContainer overline="Application UI control" title="Portal UI" subtitle="Control navigation, banners, notices and the default language of every portal without a release.">
      <RequirePlatformAdmin>
        <PortalUiControl />
      </RequirePlatformAdmin>
    </ScreenContainer>
  );
}
