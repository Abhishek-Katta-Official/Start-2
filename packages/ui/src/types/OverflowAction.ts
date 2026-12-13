export interface OverflowAction {
  label: string;
  onPress: () => void;
  isDestructive?: boolean;
  isDisabled?: boolean;
}
