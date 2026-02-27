import { beforeEach, describe, expect, it, vi } from "vitest";
import { createClientMessageId, loadQueue, persistQueue } from "./offlineQueueService";

describe("offlineQueueService", () => {
  // Sets deterministic storage and UUID mocks for queue behavior tests.
  beforeEach(() => {
    const storage = {};
    global.localStorage = {
      getItem: vi.fn((key) => storage[key] ?? null),
      setItem: vi.fn((key, value) => {
        storage[key] = value;
      }),
      removeItem: vi.fn((key) => {
        delete storage[key];
      }),
    };
    global.window = {
      crypto: {
        randomUUID: () => "uuid-test",
      },
    };
  });

  // Confirms id generation uses browser crypto when available.
  it("creates client message id using crypto randomUUID", () => {
    expect(createClientMessageId()).toBe("uuid-test");
  });

  // Confirms queue persistence round-trip through localStorage.
  it("persists and loads queue from localStorage", () => {
    const queue = [{ toUserId: "u1", content: "hello", clientMessageId: "c1" }];
    persistQueue(queue);
    expect(loadQueue()).toEqual(queue);
  });
});
