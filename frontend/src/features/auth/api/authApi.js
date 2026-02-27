import { apiClient } from "../../../shared/api/apiClient";

/**
 * Creates a new user account.
 */
export function registerUser(payload) {
  return apiClient("/auth/register", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

/**
 * Authenticates a user and returns JWT/session payload.
 */
export function loginUser(payload) {
  return apiClient("/auth/login", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}
