import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import type { PortalNoticeProps } from '../../types/PortalNoticeProps';
import { Notice } from './Notice';

export function PortalNotice({ settings }: PortalNoticeProps) {
  return settings?.isMaintenanceOn && settings.maintenanceNotice ? (
    <View style={styles.holder}>
      <Notice tone="warning" title={settings.maintenanceNotice} />
    </View>
  ) : null;
}

const styles = StyleSheet.create({
  holder: { paddingHorizontal: spacing.lg, paddingTop: spacing.md },
});
