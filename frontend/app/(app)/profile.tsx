import { View, Text, TouchableOpacity, Alert } from "react-native";
import { SafeAreaView } from "react-native-safe-area-context";
import { useAuthStore } from "@/store/authStore";

export default function ProfileScreen() {
  const { user, logout } = useAuthStore();

  function handleLogout() {
    Alert.alert("Sign Out", "Are you sure?", [
      { text: "Cancel", style: "cancel" },
      { text: "Sign Out", style: "destructive", onPress: logout },
    ]);
  }

  return (
    <SafeAreaView className="flex-1 bg-surface">
      <View className="px-4 py-4">
        <Text className="text-2xl font-bold text-primary">Profile</Text>
      </View>

      <View className="mx-4 bg-white rounded-xl p-4 shadow-sm border border-gray-100 mb-4">
        <Text className="text-sm text-muted mb-0.5">Username</Text>
        <Text className="text-base font-semibold text-primary">
          {user?.username ?? "—"}
        </Text>
        <Text className="text-sm text-muted mt-3 mb-0.5">Email</Text>
        <Text className="text-base text-primary">{user?.email ?? "—"}</Text>
      </View>

      <View className="mx-4">
        <TouchableOpacity
          onPress={handleLogout}
          className="border border-red-300 rounded-lg py-3 items-center"
        >
          <Text className="text-red-500 font-semibold">Sign Out</Text>
        </TouchableOpacity>
      </View>
    </SafeAreaView>
  );
}
