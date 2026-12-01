import { useQuery } from '@tanstack/react-query';
import { configurationApi } from '../apis/configurationApi';
import { nullWhenNotFound } from '../nullWhenNotFound';
import type { PortalUiSettings } from '../types/PortalUiSettings';

export function usePortalUi(portalKey: string) {
  const published = useQuery({
    queryKey: ['portal-ui', portalKey],
    queryFn: () => configurationApi.readPublishedPortalUi<Partial<PortalUiSettings>>(portalKey).catch(nullWhenNotFound),
    staleTime: 60_000,
  });
  return published.data?.content ?? null;
}
