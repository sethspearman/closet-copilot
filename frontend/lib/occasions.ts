import { api } from "./api";
import { Occasion } from "./types";

export const occasionsApi = {
  list: () => api.get<Occasion[]>("/api/occasions"),
};
