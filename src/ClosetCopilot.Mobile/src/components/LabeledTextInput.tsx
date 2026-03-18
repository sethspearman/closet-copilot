import { StyleSheet, Text, TextInput, View } from 'react-native';

type LabeledTextInputProps = {
  label: string;
  value: string;
  placeholder: string;
  onChangeText: (nextValue: string) => void;
};

export function LabeledTextInput({
  label,
  value,
  placeholder,
  onChangeText,
}: LabeledTextInputProps) {
  return (
    <View style={styles.wrap}>
      <Text style={styles.label}>{label}</Text>
      <TextInput
        value={value}
        placeholder={placeholder}
        placeholderTextColor="#8c978d"
        onChangeText={onChangeText}
        style={styles.input}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  wrap: {
    gap: 8,
  },
  label: {
    color: '#10212b',
    fontSize: 14,
    fontWeight: '700',
  },
  input: {
    borderRadius: 14,
    backgroundColor: '#fff8f0',
    borderWidth: 1,
    borderColor: '#d9cbbb',
    color: '#10212b',
    paddingHorizontal: 14,
    paddingVertical: 12,
    fontSize: 15,
  },
});
