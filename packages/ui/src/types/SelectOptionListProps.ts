export interface SelectOptionListProps {
  label: string;
  options: readonly string[];
  selected: readonly string[];
  allowsMultiple: boolean;
  onChoose: (option: string) => void;
}
