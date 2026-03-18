import {
  View,
  Text,
  FlatList,
  TouchableOpacity,
  ActivityIndicator,
  RefreshControl,
} from "react-native";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { Link, router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { wardrobeApi } from "@/lib/wardrobe";
import { WardrobeItem, FORMALITY_LABELS } from "@/lib/types";

function ItemCard({
  item,
  onDelete,
}: {
  item: WardrobeItem;
  onDelete: (id: number) => void;
}) {
  return (
    <TouchableOpacity
      className="bg-white rounded-xl mx-4 mb-3 p-4 shadow-sm border border-gray-100"
      onPress={() => router.push(`/(app)/wardrobe/${item.id}`)}
    >
      <View className="flex-row justify-between items-start">
        <View className="flex-1">
          <Text className="text-base font-semibold text-primary">{item.name}</Text>
          <Text className="text-sm text-muted mt-0.5">
            {item.category}
            {item.subCategory ? ` · ${item.subCategory}` : ""}
          </Text>
          <View className="flex-row mt-2 gap-2">
            <View className="bg-surface rounded-full px-2 py-0.5">
              <Text className="text-xs text-muted">{item.colorFamily}</Text>
            </View>
            <View className="bg-surface rounded-full px-2 py-0.5">
              <Text className="text-xs text-muted">{item.season}</Text>
            </View>
            <View className="bg-surface rounded-full px-2 py-0.5">
              <Text className="text-xs text-muted">
                {FORMALITY_LABELS[item.formality] ?? item.formality}
              </Text>
            </View>
          </View>
        </View>
        <TouchableOpacity
          className="ml-3 p-2"
          onPress={() => onDelete(item.id)}
        >
          <Text className="text-red-400 text-sm">Delete</Text>
        </TouchableOpacity>
      </View>
    </TouchableOpacity>
  );
}

export default function WardrobeScreen() {
  const queryClient = useQueryClient();
  const { data: items, isLoading, refetch } = useQuery({
    queryKey: ["wardrobe"],
    queryFn: wardrobeApi.list,
  });

  const deleteMutation = useMutation({
    mutationFn: wardrobeApi.delete,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["wardrobe"] }),
  });

  return (
    <SafeAreaView className="flex-1 bg-surface">
      <View className="flex-row justify-between items-center px-4 py-4">
        <Text className="text-2xl font-bold text-primary">My Wardrobe</Text>
        <Link href="/(app)/wardrobe/add" asChild>
          <TouchableOpacity className="bg-accent rounded-full w-10 h-10 items-center justify-center">
            <Text className="text-white text-xl font-light">+</Text>
          </TouchableOpacity>
        </Link>
      </View>

      {isLoading ? (
        <ActivityIndicator className="mt-12" />
      ) : !items?.length ? (
        <View className="flex-1 items-center justify-center px-8">
          <Text className="text-4xl mb-4">👔</Text>
          <Text className="text-lg font-semibold text-primary mb-2">
            Your wardrobe is empty
          </Text>
          <Text className="text-muted text-center mb-6">
            Add your first item to start getting outfit recommendations
          </Text>
          <Link href="/(app)/wardrobe/add" asChild>
            <TouchableOpacity className="bg-accent rounded-lg px-6 py-3">
              <Text className="text-white font-semibold">Add First Item</Text>
            </TouchableOpacity>
          </Link>
        </View>
      ) : (
        <FlatList
          data={items}
          keyExtractor={(item) => String(item.id)}
          renderItem={({ item }) => (
            <ItemCard item={item} onDelete={(id) => deleteMutation.mutate(id)} />
          )}
          refreshControl={
            <RefreshControl refreshing={isLoading} onRefresh={refetch} />
          }
          contentContainerClassName="pt-2 pb-8"
          ListFooterComponent={
            <Text className="text-center text-muted text-sm mt-2">
              {items.length} item{items.length !== 1 ? "s" : ""}
            </Text>
          }
        />
      )}
    </SafeAreaView>
  );
}
