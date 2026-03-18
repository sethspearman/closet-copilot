import { NativeStackScreenProps } from '@react-navigation/native-stack';

import { ChoiceChips } from '../components/ChoiceChips';
import { PrimaryButton } from '../components/PrimaryButton';
import { Screen } from '../components/Screen';
import { SectionCard } from '../components/SectionCard';
import { RootStackParamList } from '../navigation/AppNavigator';
import { useState } from 'react';

type Props = NativeStackScreenProps<RootStackParamList, 'RecommendationRequest'>;

const occasions = ['date_night', 'smart_casual', 'business_casual', 'weekend'];
const seasons = ['spring', 'summer', 'fall', 'winter'];
const dressinessLevels = ['casual', 'smart_casual', 'dressy'];

export function RecommendationRequestScreen({ navigation }: Props) {
  const [occasion, setOccasion] = useState('date_night');
  const [season, setSeason] = useState('fall');
  const [desiredDressiness, setDesiredDressiness] = useState('smart_casual');

  return (
    <Screen>
      <SectionCard
        title="Choose the situation"
        subtitle="This screen turns the core product promise into a fast mobile interaction."
      >
        <ChoiceChips options={occasions} value={occasion} onChange={setOccasion} />
      </SectionCard>

      <SectionCard
        title="Season"
        subtitle="Season is optional in the long term, but it improves recommendation relevance even in MVP."
      >
        <ChoiceChips options={seasons} value={season} onChange={setSeason} />
      </SectionCard>

      <SectionCard
        title="Dressiness target"
        subtitle="This lets us steer the same wardrobe toward more relaxed or more polished suggestions."
      >
        <ChoiceChips
          options={dressinessLevels}
          value={desiredDressiness}
          onChange={setDesiredDressiness}
        />
      </SectionCard>

      <PrimaryButton
        label="Get recommendations"
        onPress={() =>
          navigation.navigate('Recommendations', {
            occasion,
            season,
            desiredDressiness,
          })
        }
      />
    </Screen>
  );
}
