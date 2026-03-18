import { NativeStackScreenProps } from '@react-navigation/native-stack';
import { Text } from 'react-native';

import { BulletList } from '../components/BulletList';
import { HeroCard } from '../components/HeroCard';
import { PrimaryButton } from '../components/PrimaryButton';
import { Screen } from '../components/Screen';
import { SectionCard } from '../components/SectionCard';
import { RootStackParamList } from '../navigation/AppNavigator';

type Props = NativeStackScreenProps<RootStackParamList, 'Welcome'>;

export function WelcomeScreen({ navigation }: Props) {
  return (
    <Screen>
      <HeroCard
        eyebrow="Mobile MVP"
        title="A calm, practical dressing assistant."
        body="Closet Copilot helps users capture what they own, pick an occasion, and get dependable outfit ideas without the usual decision fatigue."
      >
        <PrimaryButton
          label="Start wardrobe setup"
          onPress={() => navigation.navigate('Wardrobe')}
        />
      </HeroCard>

      <SectionCard
        title="What we are building first"
        subtitle="The first mobile flow should prove the core product value before we expand into styling extras."
      >
        <BulletList
          items={[
            'Simple onboarding with a starter wardrobe checklist',
            'Fast wardrobe entry for tops, bottoms, shoes, and layers',
            'Occasion-based recommendation results from the .NET API',
          ]}
        />
      </SectionCard>

      <Text style={{ color: '#9eb8c7', fontSize: 14, lineHeight: 20 }}>
        This scaffold is intentionally light. It gives us navigation, shared UI
        patterns, and a clear place to plug in real API calls next.
      </Text>
    </Screen>
  );
}
