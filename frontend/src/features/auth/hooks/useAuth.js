import { useEffect, useMemo, useState } from "react";
import { loginUser, registerUser } from "../api/authApi";
import { STORAGE_KEYS } from "../../../shared/constants/storageKeys";
import { setUnauthorizedHandler } from "../../../shared/api/apiClient";

/**
 * Parses JSON safely and falls back when parsing fails.
 */
function safeJsonParse(value, fallback) {
  try {
    return value ? JSON.parse(value) : fallback;
  } catch {
    return fallback;
  }
}

/**
 * Owns authentication state and exposes auth actions for the app shell.
 */
export function useAuth(setStatus) {
  const [auth, setAuth] = useState(() => safeJsonParse(localStorage.getItem(STORAGE_KEYS.auth), null));
  const token = auth?.token ?? "";

  useEffect(() => {
    if (auth) {
      localStorage.setItem(STORAGE_KEYS.auth, JSON.stringify(auth));
    } else {
      localStorage.removeItem(STORAGE_KEYS.auth);
    }
  }, [auth]);

  useEffect(() => {
    setUnauthorizedHandler(() => {
      setAuth(null);
      setStatus("Session expired. Please log in again.");
    });
  }, [setStatus]);

  const actions = useMemo(
    () => ({
      async register(username, password) {
        await registerUser({ username, password });
      },
      async login(username, password) {
        const result = await loginUser({ username, password });
        setAuth({
          token: result.token,
          userId: result.userId,
          username: result.username,
        });
      },
      logout() {
        setAuth(null);
      },
    }),
    []
  );

  return { auth, token, setAuth, ...actions };
}
