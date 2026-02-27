import { useCallback, useMemo, useState } from "react";
import { fetchUsers } from "../api/usersApi";

/**
 * Manages users list state and selected conversation peer.
 */
export function useUsers(token) {
  const [users, setUsers] = useState([]);
  const [selectedUserId, setSelectedUserId] = useState("");

  const selectedUser = useMemo(
    () => users.find((user) => user.id === selectedUserId) ?? null,
    [users, selectedUserId]
  );

  const loadUsers = useCallback(async () => {
    if (!token) return;
    const data = await fetchUsers(token);
    setUsers(data);
    if (!selectedUserId && data.length > 0) {
      setSelectedUserId(data[0].id);
    }
  }, [token, selectedUserId]);

  const resetUsers = useCallback(() => {
    setUsers([]);
    setSelectedUserId("");
  }, []);

  return {
    users,
    selectedUserId,
    selectedUser,
    setSelectedUserId,
    loadUsers,
    resetUsers,
  };
}
