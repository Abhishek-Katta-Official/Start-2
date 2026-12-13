import { isColorModeSupported } from '@matrimony/config';
import { colorModeChoices } from '../../constants/colorModeChoices';
import { useColorModePreference } from '../../hooks/useColorModePreference';
import { toChoiceLabel } from '../../helpers/toChoiceLabel';
import { Notice } from '../feedback/Notice';
import { FormCard } from '../layout/FormCard';
import { SegmentedTabs } from '../navigation/SegmentedTabs';

export function AppearanceSetting() {
  const setting = useColorModePreference();
  return isColorModeSupported ? (
    <FormCard title="Appearance" subtitle="Choose light or dark, or follow this device. Kept on this device only.">
      <SegmentedTabs tabs={Object.keys(colorModeChoices)} active={toChoiceLabel(colorModeChoices, setting.preference)} onChange={(label) => setting.choose(colorModeChoices[label])} />
      {setting.needsRestart && <Notice tone="info" title="Restart to apply" message="Close and reopen the app to see the new appearance." />}
    </FormCard>
  ) : null;
}