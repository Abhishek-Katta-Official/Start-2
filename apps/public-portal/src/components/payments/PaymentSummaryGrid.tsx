import { colors } from '@matrimony/config';
import { InfoCard, ResponsiveGrid } from '@matrimony/ui';
import type { PaymentSummaryGridProps } from '../../types/PaymentSummaryGridProps';

const accents = [colors.gold, colors.accentEmerald, colors.accentSapphire];

export function PaymentSummaryGrid({ items }: PaymentSummaryGridProps) {
  return (
    <ResponsiveGrid>
      {items.map((item, index) => (
        <InfoCard key={item.title} title={item.title} value={item.value} description={item.description} accentColor={accents[index % accents.length]} />
      ))}
    </ResponsiveGrid>
  );
}
