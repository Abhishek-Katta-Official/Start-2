export interface ChoiceChipsProps {
  label: string;
  options: readonly string[];
  selected: readonly string[];
  onChange: (selected: string[]) => void;
  allowsMultiple?: boolean;
  isRequired?: boolean;
  isEdited?: boolean;
}
