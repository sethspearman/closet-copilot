export interface User {
  id: number;
  email: string;
  username: string;
}

export interface AuthResponse {
  token: string;
  user: User;
}

export interface WardrobeItem {
  id: number;
  userId: number;
  name: string;
  category: string;
  subCategory?: string;
  colorFamily: string;
  season: string;
  formality: number;
  brand?: string;
  notes?: string;
  fitNotes?: string;
  pattern?: string;
  imageUrl?: string;
  createdAt: string;
  updatedAt: string;
}

export interface CreateWardrobeItemRequest {
  name: string;
  category: string;
  subCategory?: string;
  colorFamily: string;
  season: string;
  formality: number;
  brand?: string;
  notes?: string;
  fitNotes?: string;
  pattern?: string;
  imageUrl?: string;
}

export interface Occasion {
  id: number;
  name: string;
  displayName: string;
  description?: string;
}

export interface RecommendationRequest {
  occasion: string;
  season?: string;
  anchorItemId?: number;
  desiredDressiness?: number;
}

export interface OutfitItem {
  wardrobeItemId: number;
  name: string;
  category: string;
  colorFamily: string;
  role: string;
}

export interface OutfitResult {
  score: number;
  items: OutfitItem[];
  explanations: string[];
}

export interface RecommendationResponse {
  outfits: OutfitResult[];
  message?: string;
}

export const CATEGORIES = [
  "Top",
  "Bottom",
  "Outerwear",
  "Shoes",
  "Accessory",
  "Layering",
];

export const COLOR_FAMILIES = [
  "White",
  "Black",
  "Gray",
  "Navy",
  "Blue",
  "Brown",
  "Tan",
  "Green",
  "Red",
  "Pink",
  "Purple",
  "Yellow",
  "Orange",
  "Pattern",
];

export const SEASONS = ["All", "Spring", "Summer", "Fall", "Winter"];

export const FORMALITY_LABELS: Record<number, string> = {
  1: "Very Casual",
  2: "Casual",
  3: "Smart Casual",
  4: "Business Casual",
  5: "Formal",
};
