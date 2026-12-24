export interface TextFieldProps {
  label: string;
  value: string;
  onChangeText: (value: string) => void;
  placeholder?: string;
  hint?: string;
  keyboardType?: 'default' | 'phone-pad' | 'number-pad' | 'email-address';
  maxLength?: number;
  multiline?: boolean;
  isRequired?: boolean;
  isEdited?: boolean;
  isLabelHidden?: boolean;
  isReadOnly?: boolean;
  isSecure?: boolean;
}
