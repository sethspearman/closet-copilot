import { create } from "zustand";
import { User } from "@/lib/types";
import { getToken } from "@/lib/api";
import { logout as doLogout } from "@/lib/auth";

interface AuthState {
  user: User | null;
  isLoading: boolean;
  isAuthenticated: boolean;
  setUser: (user: User) => void;
  logout: () => Promise<void>;
  checkAuth: () => Promise<void>;
}

export const useAuthStore = create<AuthState>((set) => ({
  user: null,
  isLoading: true,
  isAuthenticated: false,

  setUser: (user) => set({ user, isAuthenticated: true }),

  logout: async () => {
    await doLogout();
    set({ user: null, isAuthenticated: false });
  },

  checkAuth: async () => {
    const token = await getToken();
    if (!token) {
      set({ isLoading: false, isAuthenticated: false });
    } else {
      // Token exists — mark authenticated; user details fetched on demand
      set({ isLoading: false, isAuthenticated: true });
    }
  },
}));
