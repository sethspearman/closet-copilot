import { Pressable, StyleSheet, Text, View } from 'react-native';

type ChoiceChipsProps = {
  options: string[];
  value: string;
  onChange: (nextValue: string) => void;
};

export function ChoiceChips({ options, value, onChange }: ChoiceChipsProps) {
  return (
    <View style={styles.wrap}>
      {options.map((option) => {
        const selected = option === value;

        return (
          <Pressable
            key={option}
            onPress={() => onChange(option)}
            style={[styles.chip, selected ? styles.chipSelected : styles.chipIdle]}
          >
            <Text style={[styles.label, selected ? styles.labelSelected : styles.labelIdle]}>
              {option.replace('_', ' ')}
            </Text>
          </Pressable>
        );
      })}
    </View>
  );
}

const styles = StyleSheet.create({
  wrap: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 10,
  },
  chip: {
    borderRadius: 999,
    paddingHorizontal: 14,
    paddingVertical: 10,
  },
  chipSelected: {
    backgroundColor: '#d97a54',
  },
  chipIdle: {
    backgroundColor: '#e6ddd1',
  },
  label: {
    fontSize: 14,
    fontWeight: '700',
    textTransform: 'capitalize',
  },
  labelSelected: {
    color: '#fff8f0',
  },
  labelIdle: {
    color: '#304552',
  },
});
