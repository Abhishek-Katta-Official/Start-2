import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import type { NotificationPreferencesPanelProps } from '../../types/NotificationPreferencesPanelProps';
import { OverflowMenu } from '../actions/OverflowMenu';
import { PremiumButton } from '../actions/PremiumButton';
import { Notice } from '../feedback/Notice';
import { FormCard } from '../layout/FormCard';
import { ResponsiveGrid } from '../layout/ResponsiveGrid';
import { NotificationCategoryCard } from './NotificationCategoryCard';

export function NotificationPreferencesPanel({ categories, onToggle, isChanged, isSaving, onSave, moreActions, children }: NotificationPreferencesPanelProps) {
  return (
    <View style={styles.panel}>
      <FormCard title="What reaches you, and where" subtitle="Security alerts always come through. Everything else is your choice.">
        <ResponsiveGrid>
          {categories.map((category) => (
            <NotificationCategoryCard key={category.key} category={category} onToggle={onToggle} />
          ))}
        </ResponsiveGrid>
      </FormCard>
      {children}
      {isChanged && <Notice tone="warning" title="You have unsaved changes" message="Save to apply them. Leaving this screen discards them." />}
      <View style={styles.actions}>
        <PremiumButton label={isSaving ? 'Savingâ€¦' : 'Save settings'} isDisabled={isSaving} onPress={onSave} />
        <OverflowMenu actions={moreActions} title="Notification settings" />
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  panel: { gap: spacing.lg },
  actions: { flexDirection: 'row', flexWrap: 'wrap', alignItems: 'center', gap: spacing.sm },
});
