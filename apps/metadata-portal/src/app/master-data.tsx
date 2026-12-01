import { useState } from 'react';
import { DataTable, InfoCard, Notice, ResponsiveGrid, ScreenContainer, SegmentedTabs, humanize } from '@matrimony/ui';
import { masterDataCategories, masterDataNames } from '../constants/masterDataCategories';

export default function MasterDataScreen() {
  const [name, setName] = useState<string>(masterDataNames[0]);
  const category = masterDataCategories.find((item) => item.name === name) ?? masterDataCategories[0];
  return (
    <ScreenContainer overline="Lookup lists" title="Master Data" subtitle="Lookup lists used by forms and filters in the Public and Data Entry portals.">
      <ResponsiveGrid>
        {masterDataCategories.map((item) => <InfoCard key={item.name} title={item.name} value={String(item.values.length)} description={item.usedIn} accentColor={item.accent} />)}
      </ResponsiveGrid>
      <Notice tone="info" title="These are the lists the portals use today" message="Adding and retiring values from this screen arrives with BL-18-01 (master data management)." />
      <SegmentedTabs tabs={masterDataNames} active={name} onChange={setName} />
      <DataTable title={`${category.name} · ${category.values.length} values`} columns={['Value', 'Used in', 'Status']} rows={category.values.map((value) => ({ key: value, cells: [humanize(value), category.usedIn, 'Active'] }))} />
    </ScreenContainer>
  );
}
