import { api, setToken, clearToken } from "./api";
import { AuthResponse } from "./types";

export async function login(
  email: string,
  password: string
): Promise<AuthResponse> {
  const data = await api.post<AuthResponse>("/api/auth/login", {
    email,
    password,
  });
  await setToken(data.token);
  return data;
}

export async function register(
  email: string,
  password: string,
  username: string
): Promise<AuthResponse> {
  const data = await api.post<AuthResponse>("/api/auth/register", {
    email,
    password,
    username,
  });
  await setToken(data.token);
  return data;
}

export async function logout(): Promise<void> {
  await clearToken();
}
