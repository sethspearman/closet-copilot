import { Platform } from 'react-native';

export const apiConfig = {
  baseUrl: resolveBaseUrl(),
  recommendationsPath: '/api/recommendations',
  wardrobePath: '/api/wardrobe',
};

export type RecommendationRequest = {
  occasion: string;
  season?: string | null;
  anchorItemId?: number | null;
  desiredDressiness?: string | null;
};

export type RecommendationItem = {
  role: string;
  itemId: number;
  name: string;
};

export type RecommendationResult = {
  score: number;
  items: RecommendationItem[];
  notes: string[];
};

export type RecommendationResponse = {
  outfits: RecommendationResult[];
};

export type WardrobeItemCreateRequest = {
  name: string;
  category: string;
  subcategory: string;
  color: string;
  season: string;
  formalityLevel: string;
};

export type WardrobeItem = WardrobeItemCreateRequest & {
  id: number;
};

export async function getRecommendations(
  request: RecommendationRequest
): Promise<RecommendationResponse> {
  try {
    const response = await fetch(`${apiConfig.baseUrl}${apiConfig.recommendationsPath}`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(request),
    });

    if (!response.ok) {
      throw new Error(`Recommendation request failed with ${response.status}`);
    }

    return (await response.json()) as RecommendationResponse;
  } catch {
    return getFallbackRecommendations(request);
  }
}

let fallbackWardrobeItems: WardrobeItem[] = [
  {
    id: 1,
    name: 'Navy Oxford Shirt',
    category: 'Top',
    subcategory: 'ButtonDown',
    color: 'Navy',
    season: 'Fall',
    formalityLevel: 'SmartCasual',
  },
  {
    id: 2,
    name: 'Dark Denim',
    category: 'Bottom',
    subcategory: 'Jeans',
    color: 'Indigo',
    season: 'Fall',
    formalityLevel: 'Casual',
  },
];

export async function getWardrobeItems(): Promise<WardrobeItem[]> {
  try {
    const response = await fetch(`${apiConfig.baseUrl}${apiConfig.wardrobePath}`);

    if (!response.ok) {
      throw new Error(`Wardrobe request failed with ${response.status}`);
    }

    return (await response.json()) as WardrobeItem[];
  } catch {
    return fallbackWardrobeItems;
  }
}

export async function createWardrobeItem(
  request: WardrobeItemCreateRequest
): Promise<WardrobeItem> {
  try {
    const response = await fetch(`${apiConfig.baseUrl}${apiConfig.wardrobePath}`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(request),
    });

    if (!response.ok) {
      throw new Error(`Wardrobe create failed with ${response.status}`);
    }

    return (await response.json()) as WardrobeItem;
  } catch {
    const item: WardrobeItem = {
      id: fallbackWardrobeItems.length + 1,
      ...request,
    };

    fallbackWardrobeItems = [...fallbackWardrobeItems, item];
    return item;
  }
}

export async function deleteWardrobeItem(id: number): Promise<void> {
  try {
    const response = await fetch(`${apiConfig.baseUrl}${apiConfig.wardrobePath}/${id}`, {
      method: 'DELETE',
    });

    if (!response.ok && response.status !== 404) {
      throw new Error(`Wardrobe delete failed with ${response.status}`);
    }
  } catch {
    fallbackWardrobeItems = fallbackWardrobeItems.filter((item) => item.id !== id);
  }
}

function getFallbackRecommendations(
  request: RecommendationRequest
): RecommendationResponse {
  const simulatedResponse: RecommendationResponse = {
    outfits: [
      {
        score: 0.94,
        items: [
          { role: 'top', itemId: 12, name: 'Navy Oxford Shirt' },
          { role: 'bottom', itemId: 5, name: 'Dark Denim' },
          { role: 'shoes', itemId: 18, name: 'Brown Chelsea Boots' },
        ],
        notes: [
          `Built for ${request.occasion.replace('_', ' ')}`,
          'Good balance of polish and ease',
        ],
      },
      {
        score: 0.89,
        items: [
          { role: 'top', itemId: 16, name: 'Forest Quarter Zip' },
          { role: 'bottom', itemId: 8, name: 'Stone Chinos' },
          { role: 'shoes', itemId: 21, name: 'White Leather Sneakers' },
        ],
        notes: ['Relaxed option with strong versatility'],
      },
    ],
  };

  return simulatedResponse;
}

function resolveBaseUrl() {
  if (Platform.OS === 'android') {
    return 'http://10.0.2.2:5142';
  }

  return 'http://localhost:5142';
}
