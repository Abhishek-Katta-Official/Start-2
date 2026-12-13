import { useState } from 'react';

const preference = { isCollapsed: false };

export function useSidebarState() {
  const [isCollapsed, setIsCollapsed] = useState(preference.isCollapsed);
  const [isDrawerOpen, setIsDrawerOpen] = useState(false);
  const toggleCollapsed = () => setIsCollapsed((preference.isCollapsed = !isCollapsed));
  return { isCollapsed, toggleCollapsed, isDrawerOpen, openDrawer: () => setIsDrawerOpen(true), closeDrawer: () => setIsDrawerOpen(false) };
}
