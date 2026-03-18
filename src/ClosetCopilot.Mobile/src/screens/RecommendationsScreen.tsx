import { NativeStackScreenProps } from '@react-navigation/native-stack';
import { useEffect, useState } from 'react';
import { ActivityIndicator, StyleSheet, Text, View } from 'react-native';

import { Screen } from '../components/Screen';
import { SectionCard } from '../components/SectionCard';
import {
  RecommendationResponse,
  getRecommendations,
} from '../services/api';
import { RootStackParamList } from '../navigation/AppNavigator';

type Props = NativeStackScreenProps<RootStackParamList, 'Recommendations'>;

export function RecommendationsScreen({ route }: Props) {
  const [data, setData] = useState<RecommendationResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    setLoading(true);
    setError(null);

    void getRecommendations({
      occasion: route.params.occasion,
      season: route.params.season,
      desiredDressiness: route.params.desiredDressiness,
      anchorItemId: null,
    })
      .then((response) => {
        setData(response);
      })
      .catch(() => {
        setError('Unable to load recommendations from the API.');
      })
      .finally(() => {
        setLoading(false);
      });
  }, [route.params.desiredDressiness, route.params.occasion, route.params.season]);

  return (
    <Screen>
      <SectionCard
        title="Recommendation preview"
        subtitle={`Showing results for ${route.params.occasion.replace('_', ' ')} in ${route.params.season}.`}
      >
        {loading ? (
          <ActivityIndicator color="#d97a54" />
        ) : error ? (
          <Text style={styles.error}>{error}</Text>
        ) : (
          <View style={styles.results}>
            {data?.outfits.map((outfit, index) => (
              <View key={`${outfit.score}-${index}`} style={styles.outfit}>
                <Text style={styles.score}>
                  Score {Math.round(outfit.score * 100)}
                </Text>
                {outfit.items.map((item) => (
                  <Text key={`${index}-${item.role}-${item.itemId}`} style={styles.item}>
                    {item.role}: {item.name}
                  </Text>
                ))}
                {outfit.notes.map((note) => (
                  <Text key={`${index}-${note}`} style={styles.note}>
                    {note}
                  </Text>
                ))}
              </View>
            ))}
          </View>
        )}
      </SectionCard>
    </Screen>
  );
}

const styles = StyleSheet.create({
  results: {
    gap: 14,
  },
  outfit: {
    borderRadius: 18,
    backgroundColor: '#fff8f0',
    padding: 16,
    gap: 6,
  },
  score: {
    color: '#10212b',
    fontSize: 16,
    fontWeight: '800',
  },
  item: {
    color: '#304552',
    fontSize: 15,
    lineHeight: 22,
    textTransform: 'capitalize',
  },
  note: {
    color: '#6a5548',
    fontSize: 14,
    lineHeight: 20,
  },
  error: {
    color: '#8f3f22',
    fontSize: 15,
    lineHeight: 22,
  },
});
