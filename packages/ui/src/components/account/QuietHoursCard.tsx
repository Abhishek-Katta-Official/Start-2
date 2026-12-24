import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import type { QuietHoursCardProps } from '../../types/QuietHoursCardProps';
import { PremiumButton } from '../actions/PremiumButton';
import { SelectField } from '../inputs/SelectField';
import { ToggleSwitch } from '../inputs/ToggleSwitch';
import { FormCard } from '../layout/FormCard';
import { ResponsiveGrid } from '../layout/ResponsiveGrid';

export function QuietHoursCard({ quietHours, timeOptions, timeZoneOptions, suggestedTimeZone, onChange }: QuietHoursCardProps) {
  return (
    <FormCard title="Quiet hours" subtitle="We hold push and text alerts during these hours and send them when they end. Security alerts always come through.">
      <View style={styles.row}>
        <Text style={styles.label}>Hold alerts at night</Text>
        <ToggleSwitch label="Quiet hours" value={quietHours.isEnabled} onChange={(isEnabled) => onChange({ isEnabled })} />
      </View>
      {quietHours.isEnabled && (
        <ResponsiveGrid>
          <SelectField label="Quiet hours start" options={timeOptions} selected={[quietHours.start]} isRequired onChange={([start = quietHours.start]) => onChange({ start })} />
          <SelectField label="Quiet hours end" options={timeOptions} selected={[quietHours.end]} isRequired onChange={([end = quietHours.end]) => onChange({ end })} />
          <SelectField label="Time zone" options={timeZoneOptions} selected={[quietHours.timeZoneId]} isRequired onChange={([timeZoneId = quietHours.timeZoneId]) => onChange({ timeZoneId })} />
        </ResponsiveGrid>
      )}
      {quietHours.isEnabled && suggestedTimeZone && (
        <PremiumButton label={`Use my device time zone: ${suggestedTimeZone}`} variant="secondary" onPress={() => onChange({ timeZoneId: suggestedTimeZone })} />
      )}
    </FormCard>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: spacing.md, minHeight: 44 },
  label: { ...typography.body, color: colors.text, flexShrink: 1 },
});
