import { STORAGE_KEYS } from "../../../shared/constants/storageKeys";

/**
 * Creates an idempotency key used for retry-safe message sends.
 */
export function createClientMessageId() {
  if (window.crypto?.randomUUID) {
    return window.crypto.randomUUID();
  }

  return `msg-${Date.now()}-${Math.random().toString(36).slice(2)}`;
}

/**
 * Loads queued offline messages from localStorage.
 */
export function loadQueue() {
  try {
    const value = localStorage.getItem(STORAGE_KEYS.queue);
    return value ? JSON.parse(value) : [];
  } catch {
    return [];
  }
}

/**
 * Persists offline queue state to localStorage.
 */
export function persistQueue(queue) {
  localStorage.setItem(STORAGE_KEYS.queue, JSON.stringify(queue));
}
