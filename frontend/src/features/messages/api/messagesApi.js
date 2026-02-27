import { apiClient } from "../../../shared/api/apiClient";

/**
 * Fetches messages addressed to the current user.
 */
export function fetchInbox(token) {
  return apiClient("/messages/inbox", {}, token);
}

/**
 * Fetches the full message thread with another user.
 */
export function fetchThread(token, otherUserId) {
  return apiClient(`/messages/thread/${otherUserId}`, {}, token);
}

/**
 * Sends a single message payload to the backend.
 */
export function sendMessageApi(token, payload) {
  return apiClient(
    "/messages/send",
    {
      method: "POST",
      body: JSON.stringify(payload),
    },
    token
  );
}
