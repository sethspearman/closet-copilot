import { StyleSheet, Text, View } from 'react-native';

type BulletListProps = {
  items: string[];
  tone?: 'light' | 'dark';
};

export function BulletList({ items, tone = 'dark' }: BulletListProps) {
  return (
    <View style={styles.list}>
      {items.map((item) => (
        <View key={item} style={styles.row}>
          <View
            style={[
              styles.dot,
              tone === 'light' ? styles.dotLight : styles.dotDark,
            ]}
          />
          <Text
            style={[
              styles.text,
              tone === 'light' ? styles.textLight : styles.textDark,
            ]}
          >
            {item}
          </Text>
        </View>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  list: {
    gap: 10,
  },
  row: {
    flexDirection: 'row',
    alignItems: 'flex-start',
    gap: 10,
  },
  dot: {
    marginTop: 8,
    width: 7,
    height: 7,
    borderRadius: 999,
  },
  dotLight: {
    backgroundColor: '#d97a54',
  },
  dotDark: {
    backgroundColor: '#24404d',
  },
  text: {
    flex: 1,
    fontSize: 15,
    lineHeight: 22,
  },
  textLight: {
    color: '#d6e1e7',
  },
  textDark: {
    color: '#304552',
  },
});
