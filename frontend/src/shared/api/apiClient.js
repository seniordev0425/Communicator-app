import { env } from "../../config/env";

let onUnauthorized = null;

/**
 * Registers a global callback used when the API returns 401.
 */
export function setUnauthorizedHandler(handler) {
  onUnauthorized = handler;
}

/**
 * Sends an HTTP request to the backend and normalizes API errors.
 */
export async function apiClient(path, options = {}, token) {
  const response = await fetch(`${env.apiBaseUrl}${path}`, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...(options.headers ?? {}),
    },
  });

  if (response.status === 401) {
    onUnauthorized?.();
    throw new Error("Unauthorized. Please log in again.");
  }

  const hasJson = response.headers.get("content-type")?.includes("application/json");
  const data = hasJson ? await response.json() : null;

  if (!response.ok) {
    throw new Error(data?.error ?? "Request failed.");
  }

  return data;
}
