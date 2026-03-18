import { PropsWithChildren } from 'react';
import { StyleSheet, Text, View } from 'react-native';

type SectionCardProps = PropsWithChildren<{
  title: string;
  subtitle?: string;
}>;

export function SectionCard({
  title,
  subtitle,
  children,
}: SectionCardProps) {
  return (
    <View style={styles.card}>
      <Text style={styles.title}>{title}</Text>
      {subtitle ? <Text style={styles.subtitle}>{subtitle}</Text> : null}
      {children}
    </View>
  );
}

const styles = StyleSheet.create({
  card: {
    backgroundColor: '#f4ede2',
    borderRadius: 24,
    padding: 20,
    gap: 12,
  },
  title: {
    color: '#10212b',
    fontSize: 20,
    fontWeight: '800',
  },
  subtitle: {
    color: '#4b5d67',
    fontSize: 15,
    lineHeight: 22,
  },
});
