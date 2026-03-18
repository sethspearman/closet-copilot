import { api } from "./api";
import { WardrobeItem, CreateWardrobeItemRequest } from "./types";

export const wardrobeApi = {
  list: () => api.get<WardrobeItem[]>("/api/wardrobe"),
  get: (id: number) => api.get<WardrobeItem>(`/api/wardrobe/${id}`),
  create: (body: CreateWardrobeItemRequest) =>
    api.post<WardrobeItem>("/api/wardrobe", body),
  update: (id: number, body: Partial<CreateWardrobeItemRequest>) =>
    api.put<WardrobeItem>(`/api/wardrobe/${id}`, body),
  delete: (id: number) => api.delete(`/api/wardrobe/${id}`),
};
