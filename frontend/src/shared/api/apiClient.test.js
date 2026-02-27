import { describe, expect, it, vi } from "vitest";
import { apiClient, setUnauthorizedHandler } from "./apiClient";

describe("apiClient", () => {
  // Verifies that 401 responses trigger centralized sign-out behavior.
  it("calls unauthorized handler on 401 responses", async () => {
    const onUnauthorized = vi.fn();
    setUnauthorizedHandler(onUnauthorized);

    global.fetch = vi.fn(async () => ({
      status: 401,
      ok: false,
      headers: {
        get: () => "application/json",
      },
      json: async () => ({ error: "Unauthorized" }),
    }));

    await expect(apiClient("/users")).rejects.toThrow("Unauthorized. Please log in again.");
    expect(onUnauthorized).toHaveBeenCalledTimes(1);
  });
});
