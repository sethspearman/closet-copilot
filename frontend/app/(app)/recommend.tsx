import { useState } from "react";
import {
  View,
  Text,
  TouchableOpacity,
  ScrollView,
  ActivityIndicator,
  FlatList,
} from "react-native";
import { useMutation, useQuery } from "@tanstack/react-query";
import { SafeAreaView } from "react-native-safe-area-context";
import { occasionsApi } from "@/lib/occasions";
import { recommendationsApi } from "@/lib/recommendations";
import { OutfitResult, SEASONS } from "@/lib/types";

function OccasionPill({
  label,
  selected,
  onPress,
}: {
  label: string;
  selected: boolean;
  onPress: () => void;
}) {
  return (
    <TouchableOpacity
      onPress={onPress}
      className={`px-4 py-2 rounded-full mr-2 mb-2 border ${
        selected ? "bg-accent border-accent" : "bg-white border-gray-300"
      }`}
    >
      <Text
        className={`text-sm font-medium ${
          selected ? "text-white" : "text-primary"
        }`}
      >
        {label}
      </Text>
    </TouchableOpacity>
  );
}

function OutfitCard({ outfit, index }: { outfit: OutfitResult; index: number }) {
  const itemsByRole = outfit.items.reduce(
    (acc, item) => {
      const key = item.role || item.category;
      if (!acc[key]) acc[key] = [];
      acc[key].push(item);
      return acc;
    },
    {} as Record<string, typeof outfit.items>
  );

  return (
    <View className="bg-white rounded-xl mx-4 mb-4 p-4 shadow-sm border border-gray-100">
      <View className="flex-row justify-between items-center mb-3">
        <Text className="font-bold text-primary text-base">
          Look {index + 1}
        </Text>
        <View className="bg-accent/10 rounded-full px-2 py-0.5">
          <Text className="text-accent text-xs font-medium">
            Score: {outfit.score}
          </Text>
        </View>
      </View>

      {Object.entries(itemsByRole).map(([role, items]) => (
        <View key={role} className="mb-1.5">
          <Text className="text-xs text-muted uppercase tracking-wide mb-0.5">
            {role}
          </Text>
          {items.map((item) => (
            <Text key={item.wardrobeItemId} className="text-sm text-primary">
              {item.name}{" "}
              <Text className="text-muted">({item.colorFamily})</Text>
            </Text>
          ))}
        </View>
      ))}

      {outfit.explanations?.length > 0 && (
        <View className="mt-3 pt-3 border-t border-gray-100">
          {outfit.explanations.map((note, i) => (
            <Text key={i} className="text-xs text-muted italic">
              • {note}
            </Text>
          ))}
        </View>
      )}
    </View>
  );
}

export default function RecommendScreen() {
  const [selectedOccasion, setSelectedOccasion] = useState<string | null>(null);
  const [selectedSeason, setSelectedSeason] = useState<string>("All");

  const { data: occasions, isLoading: loadingOccasions } = useQuery({
    queryKey: ["occasions"],
    queryFn: occasionsApi.list,
  });

  const { mutate, data, isPending, error, reset } = useMutation({
    mutationFn: recommendationsApi.get,
  });

  function handleGetOutfits() {
    if (!selectedOccasion) return;
    reset();
    mutate({
      occasion: selectedOccasion,
      season: selectedSeason === "All" ? undefined : selectedSeason,
    });
  }

  return (
    <SafeAreaView className="flex-1 bg-surface">
      <ScrollView contentContainerClassName="pb-8">
        <View className="px-4 py-4">
          <Text className="text-2xl font-bold text-primary mb-1">
            What Should I Wear?
          </Text>
          <Text className="text-muted text-sm">
            Pick an occasion and we'll build your outfit
          </Text>
        </View>

        <View className="px-4 mb-4">
          <Text className="text-sm font-semibold text-primary mb-2">
            Occasion
          </Text>
          {loadingOccasions ? (
            <ActivityIndicator />
          ) : (
            <View className="flex-row flex-wrap">
              {occasions?.map((occ) => (
                <OccasionPill
                  key={occ.id}
                  label={occ.displayName}
                  selected={selectedOccasion === occ.name}
                  onPress={() => setSelectedOccasion(occ.name)}
                />
              ))}
            </View>
          )}
        </View>

        <View className="px-4 mb-6">
          <Text className="text-sm font-semibold text-primary mb-2">
            Season
          </Text>
          <ScrollView horizontal showsHorizontalScrollIndicator={false}>
            <View className="flex-row gap-2">
              {SEASONS.map((s) => (
                <OccasionPill
                  key={s}
                  label={s}
                  selected={selectedSeason === s}
                  onPress={() => setSelectedSeason(s)}
                />
              ))}
            </View>
          </ScrollView>
        </View>

        <View className="px-4 mb-6">
          <TouchableOpacity
            onPress={handleGetOutfits}
            disabled={!selectedOccasion || isPending}
            className={`rounded-lg py-4 items-center ${
              selectedOccasion ? "bg-accent" : "bg-gray-300"
            }`}
          >
            {isPending ? (
              <ActivityIndicator color="#fff" />
            ) : (
              <Text className="text-white font-semibold text-base">
                Get Outfit Ideas
              </Text>
            )}
          </TouchableOpacity>
        </View>

        {error && (
          <View className="mx-4 mb-4 bg-red-50 rounded-lg p-3">
            <Text className="text-red-600 text-sm">
              {(error as Error).message}
            </Text>
          </View>
        )}

        {data && (
          <>
            {data.outfits.length === 0 ? (
              <View className="items-center px-8 py-6">
                <Text className="text-4xl mb-3">🤷</Text>
                <Text className="text-base font-semibold text-primary mb-1">
                  No outfits found
                </Text>
                <Text className="text-muted text-center text-sm">
                  {data.message ?? "Try adding more wardrobe items or adjusting the season."}
                </Text>
              </View>
            ) : (
              <>
                <View className="px-4 mb-3">
                  <Text className="text-base font-semibold text-primary">
                    {data.outfits.length} outfit
                    {data.outfits.length !== 1 ? "s" : ""} for{" "}
                    {occasions?.find((o) => o.name === selectedOccasion)
                      ?.displayName ?? selectedOccasion}
                  </Text>
                </View>
                {data.outfits.map((outfit, i) => (
                  <OutfitCard key={i} outfit={outfit} index={i} />
                ))}
              </>
            )}
          </>
        )}
      </ScrollView>
    </SafeAreaView>
  );
}
