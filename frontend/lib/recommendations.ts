import { api } from "./api";
import { RecommendationRequest, RecommendationResponse } from "./types";

export const recommendationsApi = {
  get: (request: RecommendationRequest) =>
    api.post<RecommendationResponse>("/api/recommendations", request),
};
