import { PropsWithChildren } from 'react';
import { StyleSheet, Text, View } from 'react-native';

type HeroCardProps = PropsWithChildren<{
  eyebrow: string;
  title: string;
  body: string;
}>;

export function HeroCard({ eyebrow, title, body, children }: HeroCardProps) {
  return (
    <View style={styles.card}>
      <Text style={styles.eyebrow}>{eyebrow}</Text>
      <Text style={styles.title}>{title}</Text>
      <Text style={styles.body}>{body}</Text>
      {children}
    </View>
  );
}

const styles = StyleSheet.create({
  card: {
    backgroundColor: '#17303c',
    borderRadius: 28,
    padding: 24,
    gap: 12,
  },
  eyebrow: {
    color: '#9eb8c7',
    fontSize: 13,
    fontWeight: '700',
    letterSpacing: 1.1,
    textTransform: 'uppercase',
  },
  title: {
    color: '#f5efe4',
    fontSize: 32,
    fontWeight: '800',
    lineHeight: 38,
  },
  body: {
    color: '#d6e1e7',
    fontSize: 16,
    lineHeight: 25,
  },
});
