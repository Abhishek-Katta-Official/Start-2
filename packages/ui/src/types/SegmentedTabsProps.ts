export interface SegmentedTabsProps {
  tabs: readonly string[];
  active: string;
  onChange: (tab: string) => void;
}
