import { StyleSheet, Text, TextInput, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import { FieldLabel } from './FieldLabel';
import type { TextFieldProps } from '../../types/TextFieldProps';

export function TextField({ label, value, onChangeText, placeholder, hint, keyboardType = 'default', maxLength, multiline, isRequired, isEdited, isLabelHidden, isReadOnly, isSecure }: TextFieldProps) {
  return (
    <View style={styles.field}>
      {!isLabelHidden && <FieldLabel label={label} isRequired={isRequired} isEdited={isEdited} />}
      <TextInput
        accessibilityLabel={label}
        value={value}
        onChangeText={onChangeText}
        placeholder={placeholder}
        placeholderTextColor={colors.mutedText}
        keyboardType={keyboardType}
        maxLength={maxLength}
        multiline={multiline}
        editable={!isReadOnly}
        secureTextEntry={isSecure}
        autoCapitalize={isSecure || keyboardType === 'email-address' ? 'none' : undefined}
        style={[styles.input, multiline && styles.multiline, isEdited && styles.edited, isReadOnly && styles.readOnly]}
      />
      {hint && <Text style={styles.hint}>{hint}</Text>}
    </View>
  );
}

const styles = StyleSheet.create({
  field: { gap: spacing.xs, flexGrow: 1, minWidth: 220 },
  input: {
    ...typography.body,
    color: colors.text,
    backgroundColor: colors.surface,
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: radius.sm,
    paddingHorizontal: spacing.md,
    paddingVertical: 12,
  },
  multiline: { minHeight: 96, textAlignVertical: 'top' },
  edited: { borderColor: colors.gold, borderWidth: 1.5 },
  readOnly: { backgroundColor: colors.surfaceMuted },
  hint: { ...typography.caption, color: colors.mutedText },
});
