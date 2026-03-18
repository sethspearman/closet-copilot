import { NavigationContainer, DefaultTheme } from '@react-navigation/native';
import { createNativeStackNavigator } from '@react-navigation/native-stack';

import { RecommendationRequestScreen } from '../screens/RecommendationRequestScreen';
import { RecommendationsScreen } from '../screens/RecommendationsScreen';
import { WelcomeScreen } from '../screens/WelcomeScreen';
import { WardrobeScreen } from '../screens/WardrobeScreen';

export type RootStackParamList = {
  Welcome: undefined;
  Wardrobe: undefined;
  RecommendationRequest: undefined;
  Recommendations: {
    occasion: string;
    season: string;
    desiredDressiness: string;
  };
};

const Stack = createNativeStackNavigator<RootStackParamList>();

const navigationTheme = {
  ...DefaultTheme,
  colors: {
    ...DefaultTheme.colors,
    background: '#10212b',
    card: '#10212b',
    primary: '#d97a54',
    text: '#f5efe4',
    border: '#24404d',
  },
};

export function AppNavigator() {
  return (
    <NavigationContainer theme={navigationTheme}>
      <Stack.Navigator
        initialRouteName="Welcome"
        screenOptions={{
          headerStyle: {
            backgroundColor: '#10212b',
          },
          headerTintColor: '#f5efe4',
          headerTitleStyle: {
            fontWeight: '700',
          },
          contentStyle: {
            backgroundColor: '#10212b',
          },
        }}
      >
        <Stack.Screen
          name="Welcome"
          component={WelcomeScreen}
          options={{ title: 'Closet Copilot' }}
        />
        <Stack.Screen
          name="Wardrobe"
          component={WardrobeScreen}
          options={{ title: 'Wardrobe Setup' }}
        />
        <Stack.Screen
          name="RecommendationRequest"
          component={RecommendationRequestScreen}
          options={{ title: 'What Should I Wear?' }}
        />
        <Stack.Screen
          name="Recommendations"
          component={RecommendationsScreen}
          options={{ title: 'Recommendations' }}
        />
      </Stack.Navigator>
    </NavigationContainer>
  );
}
