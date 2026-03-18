import { useState } from "react";
import {
  View,
  Text,
  TextInput,
  TouchableOpacity,
  ScrollView,
  ActivityIndicator,
  Alert,
} from "react-native";
import { router } from "expo-router";
import { useMutation, useQueryClient } from "@tanstack/react-query";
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

function Field({
  label,
  value,
  onChange,
  placeholder,
  optional,
}: {
  label: string;
  value: string;
  onChange: (v: string) => void;
  placeholder?: string;
  optional?: boolean;
}) {
  return (
    <View className="mb-4">
      <Text className="text-sm font-medium text-primary mb-1.5">
        {label}
        {optional && <Text className="text-muted"> (optional)</Text>}
      </Text>
      <TextInput
        className="border border-gray-300 rounded-lg px-4 py-3 text-base bg-white"
        placeholder={placeholder ?? label}
        value={value}
        onChangeText={onChange}
      />
    </View>
  );
}

const FORMALITY_OPTIONS = [1, 2, 3, 4, 5] as const;

export default function AddItemScreen() {
  const queryClient = useQueryClient();
  const [form, setForm] = useState<CreateWardrobeItemRequest>({
    name: "",
    category: CATEGORIES[0],
    colorFamily: COLOR_FAMILIES[0],
    season: SEASONS[0],
    formality: 2,
  });

  const set = <K extends keyof CreateWardrobeItemRequest>(
    key: K,
    value: CreateWardrobeItemRequest[K]
  ) => setForm((f) => ({ ...f, [key]: value }));

  const mutation = useMutation({
    mutationFn: wardrobeApi.create,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["wardrobe"] });
      router.back();
    },
    onError: (e: any) => Alert.alert("Error", e.message),
  });

  function handleSave() {
    if (!form.name.trim()) {
      Alert.alert("Name is required");
      return;
    }
    mutation.mutate(form);
  }

  return (
    <SafeAreaView className="flex-1 bg-surface">
      <View className="flex-row items-center px-4 py-4">
        <TouchableOpacity onPress={() => router.back()} className="mr-3 p-1">
          <Text className="text-accent text-base">← Back</Text>
        </TouchableOpacity>
        <Text className="text-xl font-bold text-primary flex-1">Add Item</Text>
        <TouchableOpacity
          onPress={handleSave}
          disabled={mutation.isPending}
          className="bg-accent rounded-lg px-4 py-2"
        >
          {mutation.isPending ? (
            <ActivityIndicator color="#fff" size="small" />
          ) : (
            <Text className="text-white font-semibold">Save</Text>
          )}
        </TouchableOpacity>
      </View>

      <ScrollView className="px-4" contentContainerClassName="pb-8">
        <Field
          label="Name"
          value={form.name}
          onChange={(v) => set("name", v)}
          placeholder="e.g. Navy Chinos"
        />

        <ChipSelect
          label="Category"
          options={CATEGORIES}
          value={form.category}
          onChange={(v) => set("category", v)}
        />

        <Field
          label="Subcategory"
          value={form.subCategory ?? ""}
          onChange={(v) => set("subCategory", v || undefined)}
          placeholder="e.g. Chinos, Oxford, Bomber"
          optional
        />

        <ChipSelect
          label="Color Family"
          options={COLOR_FAMILIES}
          value={form.colorFamily}
          onChange={(v) => set("colorFamily", v)}
        />

        <ChipSelect
          label="Season"
          options={SEASONS}
          value={form.season}
          onChange={(v) => set("season", v)}
        />

        <ChipSelect
          label="Formality"
          options={[...FORMALITY_OPTIONS]}
          value={form.formality}
          onChange={(v) => set("formality", v)}
          display={(v) => FORMALITY_LABELS[v] ?? String(v)}
        />

        <Field
          label="Brand"
          value={form.brand ?? ""}
          onChange={(v) => set("brand", v || undefined)}
          optional
        />

        <Field
          label="Notes"
          value={form.notes ?? ""}
          onChange={(v) => set("notes", v || undefined)}
          placeholder="Any styling notes..."
          optional
        />
      </ScrollView>
    </SafeAreaView>
  );
}
