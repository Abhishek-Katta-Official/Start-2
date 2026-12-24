import type { NotificationChannelChoice } from './NotificationChannelChoice';

export interface NotificationChannelSwitchProps {
  choice: NotificationChannelChoice;
  onToggle: (choiceKey: string, isOn: boolean) => void;
}
