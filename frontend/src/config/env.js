const rawApiBase = import.meta.env.VITE_API_BASE_URL ?? "http://localhost:5062";

export const env = {
  apiBaseUrl: rawApiBase.replace(/\/+$/, ""),
};
