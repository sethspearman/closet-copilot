import { useState, useEffect } from "react";
import {
  View,
  Text,
  TextInput,
  TouchableOpacity,
  ScrollView,
  ActivityIndicator,
  Alert,
} from "react-native";
import { router, useLocalSearchParams } from "expo-router";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { SafeAreaView } from "react-native-safe-area-context";
import { wardrobeApi } from "@/lib/wardrobe";
import {
  CreateWardrobeItemRequest,
  CATEGORIES,
  COLOR_FAMILIES,
  SEASONS,
  FORMALITY_LABELS,
} from "@/lib/types";

function ChipSelect<T extends string | number>({
  label,
  options,
  value,
  onChange,
  display,
}: {
  label: string;
  options: T[];
  value: T;
  onChange: (v: T) => void;
  display?: (v: T) => string;
}) {
  return (
    <View className="mb-4">
      <Text className="text-sm font-medium text-primary mb-2">{label}</Text>
      <ScrollView horizontal showsHorizontalScrollIndicator={false}>
        <View className="flex-row gap-2">
          {options.map((opt) => (
            <TouchableOpacity
              key={String(opt)}
              onPress={() => onChange(opt)}
              className={`px-3 py-1.5 rounded-full border ${
                value === opt
                  ? "bg-accent border-accent"
                  : "bg-white border-gray-300"
              }`}
            >
              <Text
                className={`text-sm ${
                  value === opt ? "text-white font-medium" : "text-primary"
                }`}
              >
                {display ? display(opt) : String(opt)}
              </Text>
            </TouchableOpacity>
          ))}
        </View>
      </ScrollView>
    </View>
  );
}

const FORMALITY_OPTIONS = [1, 2, 3, 4, 5] as const;

export default function EditItemScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const itemId = Number(id);
  const queryClient = useQueryClient();

  const { data: item, isLoading } = useQuery({
    queryKey: ["wardrobe", itemId],
    queryFn: () => wardrobeApi.get(itemId),
  });

  const [form, setForm] = useState<Partial<CreateWardrobeItemRequest>>({});

  useEffect(() => {
    if (item) {
      setForm({
        name: item.name,
        category: item.category,
        subCategory: item.subCategory,
        colorFamily: item.colorFamily,
        season: item.season,
        formality: item.formality,
        brand: item.brand,
        notes: item.notes,
        fitNotes: item.fitNotes,
        pattern: item.pattern,
      });
    }
  }, [item]);

  const set = <K extends keyof CreateWardrobeItemRequest>(
    key: K,
    value: CreateWardrobeItemRequest[K]
  ) => setForm((f) => ({ ...f, [key]: value }));

  const updateMutation = useMutation({
    mutationFn: (data: Partial<CreateWardrobeItemRequest>) =>
      wardrobeApi.update(itemId, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["wardrobe"] });
      router.back();
    },
    onError: (e: any) => Alert.alert("Error", e.message),
  });

  if (isLoading) {
    return (
      <SafeAreaView className="flex-1 bg-surface items-center justify-center">
        <ActivityIndicator />
      </SafeAreaView>
    );
  }

  return (
    <SafeAreaView className="flex-1 bg-surface">
      <View className="flex-row items-center px-4 py-4">
        <TouchableOpacity onPress={() => router.back()} className="mr-3 p-1">
          <Text className="text-accent text-base">← Back</Text>
        </TouchableOpacity>
        <Text className="text-xl font-bold text-primary flex-1">Edit Item</Text>
        <TouchableOpacity
          onPress={() => updateMutation.mutate(form)}
          disabled={updateMutation.isPending}
          className="bg-accent rounded-lg px-4 py-2"
        >
          {updateMutation.isPending ? (
            <ActivityIndicator color="#fff" size="small" />
          ) : (
            <Text className="text-white font-semibold">Save</Text>
          )}
        </TouchableOpacity>
      </View>

      <ScrollView className="px-4" contentContainerClassName="pb-8">
        <View className="mb-4">
          <Text className="text-sm font-medium text-primary mb-1.5">Name</Text>
          <TextInput
            className="border border-gray-300 rounded-lg px-4 py-3 text-base bg-white"
            value={form.name ?? ""}
            onChangeText={(v) => set("name", v)}
          />
        </View>

        <ChipSelect
          label="Category"
          options={CATEGORIES}
          value={form.category ?? CATEGORIES[0]}
          onChange={(v) => set("category", v)}
        />

        <ChipSelect
          label="Color Family"
          options={COLOR_FAMILIES}
          value={form.colorFamily ?? COLOR_FAMILIES[0]}
          onChange={(v) => set("colorFamily", v)}
        />

        <ChipSelect
          label="Season"
          options={SEASONS}
          value={form.season ?? SEASONS[0]}
          onChange={(v) => set("season", v)}
        />

        <ChipSelect
          label="Formality"
          options={[...FORMALITY_OPTIONS]}
          value={form.formality ?? 2}
          onChange={(v) => set("formality", v)}
          display={(v) => FORMALITY_LABELS[v] ?? String(v)}
        />
      </ScrollView>
    </SafeAreaView>
  );
}
