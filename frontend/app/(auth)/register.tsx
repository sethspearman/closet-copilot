import { useState } from "react";
import {
  View,
  Text,
  TextInput,
  TouchableOpacity,
  ActivityIndicator,
  KeyboardAvoidingView,
  Platform,
  ScrollView,
} from "react-native";
import { Link } from "expo-router";
import { register } from "@/lib/auth";
import { useAuthStore } from "@/store/authStore";

export default function RegisterScreen() {
  const [email, setEmail] = useState("");
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const setUser = useAuthStore((s) => s.setUser);

  async function handleRegister() {
    if (!email || !password || !username) {
      setError("All fields are required.");
      return;
    }
    setLoading(true);
    setError(null);
    try {
      const { user } = await register(email, password, username);
      setUser(user);
    } catch (e: any) {
      setError(e.message || "Registration failed.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <KeyboardAvoidingView
      className="flex-1 bg-white"
      behavior={Platform.OS === "ios" ? "padding" : undefined}
    >
      <ScrollView contentContainerClassName="flex-1 justify-center px-6 py-12">
        <Text className="text-3xl font-bold text-primary mb-2">
          Create Account
        </Text>
        <Text className="text-muted mb-8">
          Start building your wardrobe profile
        </Text>

        <TextInput
          className="border border-gray-300 rounded-lg px-4 py-3 mb-3 text-base"
          placeholder="Username"
          autoCapitalize="none"
          value={username}
          onChangeText={setUsername}
        />
        <TextInput
          className="border border-gray-300 rounded-lg px-4 py-3 mb-3 text-base"
          placeholder="Email"
          autoCapitalize="none"
          keyboardType="email-address"
          value={email}
          onChangeText={setEmail}
        />
        <TextInput
          className="border border-gray-300 rounded-lg px-4 py-3 mb-4 text-base"
          placeholder="Password"
          secureTextEntry
          value={password}
          onChangeText={setPassword}
        />

        {error && (
          <Text className="text-red-500 mb-3 text-sm">{error}</Text>
        )}

        <TouchableOpacity
          className="bg-accent rounded-lg py-4 items-center mb-4"
          onPress={handleRegister}
          disabled={loading}
        >
          {loading ? (
            <ActivityIndicator color="#fff" />
          ) : (
            <Text className="text-white font-semibold text-base">
              Create Account
            </Text>
          )}
        </TouchableOpacity>

        <Link href="/(auth)/login" asChild>
          <TouchableOpacity className="items-center">
            <Text className="text-muted text-sm">
              Already have an account?{" "}
              <Text className="text-accent font-semibold">Sign In</Text>
            </Text>
          </TouchableOpacity>
        </Link>
      </ScrollView>
    </KeyboardAvoidingView>
  );
}
