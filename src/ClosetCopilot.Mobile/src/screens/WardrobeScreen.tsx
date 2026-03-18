import { useEffect, useState } from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import { NativeStackScreenProps } from '@react-navigation/native-stack';

import { BulletList } from '../components/BulletList';
import { ChoiceChips } from '../components/ChoiceChips';
import { LabeledTextInput } from '../components/LabeledTextInput';
import { PrimaryButton } from '../components/PrimaryButton';
import { Screen } from '../components/Screen';
import { SectionCard } from '../components/SectionCard';
import { RootStackParamList } from '../navigation/AppNavigator';
import {
  WardrobeItem,
  createWardrobeItem,
  deleteWardrobeItem,
  getWardrobeItems,
} from '../services/api';

type Props = NativeStackScreenProps<RootStackParamList, 'Wardrobe'>;

const categories = ['Top', 'Bottom', 'Shoes', 'Outerwear'];
const seasons = ['Spring', 'Summer', 'Fall', 'Winter'];
const formalityLevels = ['Casual', 'SmartCasual', 'Dressy'];

export function WardrobeScreen({ navigation }: Props) {
  const [items, setItems] = useState<WardrobeItem[]>([]);
  const [name, setName] = useState('');
  const [subcategory, setSubcategory] = useState('');
  const [color, setColor] = useState('');
  const [category, setCategory] = useState('Top');
  const [season, setSeason] = useState('Fall');
  const [formalityLevel, setFormalityLevel] = useState('SmartCasual');
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    void getWardrobeItems().then(setItems);
  }, []);

  const canContinue = items.length > 0;

  async function handleSave() {
    if (!name.trim() || !subcategory.trim() || !color.trim()) {
      setError('Name, subcategory, and color are required.');
      return;
    }

    setSaving(true);
    setError(null);

    const created = await createWardrobeItem({
      name: name.trim(),
      category,
      subcategory: subcategory.trim(),
      color: color.trim(),
      season,
      formalityLevel,
    });

    setItems((currentItems) => [...currentItems, created]);
    setName('');
    setSubcategory('');
    setColor('');
    setSaving(false);
  }

  async function handleDelete(id: number) {
    await deleteWardrobeItem(id);
    setItems((currentItems) => currentItems.filter((item) => item.id !== id));
  }

  return (
    <Screen>
      <SectionCard
        title="Starter wardrobe capture"
        subtitle="The onboarding prompt from the PRD can become a guided mobile checklist rather than a long form."
      >
        <BulletList
          items={[
            '2 tops',
            '2 layering pieces',
            '2 bottoms',
            '2 shoes',
            'Optional extras after first recommendations unlock',
          ]}
        />
      </SectionCard>

      <SectionCard
        title="Add an item"
        subtitle="This is the first real capture form. It uses the same core wardrobe fields the backend expects."
      >
        <LabeledTextInput
          label="Name"
          value={name}
          placeholder="Navy Oxford Shirt"
          onChangeText={setName}
        />
        <LabeledTextInput
          label="Subcategory"
          value={subcategory}
          placeholder="ButtonDown"
          onChangeText={setSubcategory}
        />
        <LabeledTextInput
          label="Color"
          value={color}
          placeholder="Navy"
          onChangeText={setColor}
        />
        <Text style={styles.sectionLabel}>Category</Text>
        <ChoiceChips options={categories} value={category} onChange={setCategory} />
        <Text style={styles.sectionLabel}>Season</Text>
        <ChoiceChips options={seasons} value={season} onChange={setSeason} />
        <Text style={styles.sectionLabel}>Formality</Text>
        <ChoiceChips
          options={formalityLevels}
          value={formalityLevel}
          onChange={setFormalityLevel}
        />
        {error ? <Text style={styles.error}>{error}</Text> : null}
        <PrimaryButton
          label={saving ? 'Saving...' : 'Save item'}
          onPress={() => {
            void handleSave();
          }}
        />
      </SectionCard>

      <SectionCard
        title={`Saved items (${items.length})`}
        subtitle="This list comes from the API when available, with a local fallback for mobile-only testing."
      >
        {items.length === 0 ? (
          <Text style={styles.empty}>No items yet. Add one above to unlock the next step.</Text>
        ) : (
          <View style={styles.items}>
            {items.map((item) => (
              <View key={item.id} style={styles.itemCard}>
                <View style={styles.itemHeader}>
                  <Text style={styles.itemName}>{item.name}</Text>
                  <Pressable onPress={() => void handleDelete(item.id)}>
                    <Text style={styles.deleteAction}>Remove</Text>
                  </Pressable>
                </View>
                <Text style={styles.itemMeta}>
                  {item.category} • {item.subcategory} • {item.color}
                </Text>
                <Text style={styles.itemMeta}>
                  {item.season} • {item.formalityLevel}
                </Text>
              </View>
            ))}
          </View>
        )}
      </SectionCard>

      <PrimaryButton
        label="Continue to occasion picker"
        onPress={() => navigation.navigate('RecommendationRequest')}
      />
      {!canContinue ? (
        <Text style={styles.hint}>
          You can still continue, but saving at least one item makes the flow feel more grounded.
        </Text>
      ) : null}
    </Screen>
  );
}

const styles = StyleSheet.create({
  sectionLabel: {
    color: '#10212b',
    fontSize: 14,
    fontWeight: '700',
    marginTop: 4,
  },
  error: {
    color: '#8f3f22',
    fontSize: 14,
    lineHeight: 20,
  },
  empty: {
    color: '#4b5d67',
    fontSize: 15,
    lineHeight: 22,
  },
  items: {
    gap: 12,
  },
  itemCard: {
    backgroundColor: '#fff8f0',
    borderRadius: 16,
    padding: 14,
    gap: 4,
  },
  itemHeader: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: 12,
  },
  itemName: {
    color: '#10212b',
    fontSize: 16,
    fontWeight: '800',
  },
  deleteAction: {
    color: '#8f3f22',
    fontSize: 14,
    fontWeight: '700',
  },
  itemMeta: {
    color: '#51646f',
    fontSize: 14,
    lineHeight: 20,
  },
  hint: {
    color: '#9eb8c7',
    fontSize: 13,
    lineHeight: 19,
  },
});
