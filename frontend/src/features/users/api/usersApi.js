import { apiClient } from "../../../shared/api/apiClient";

/**
 * Fetches users visible to the current authenticated user.
 */
export function fetchUsers(token) {
  return apiClient("/users", {}, token);
}
