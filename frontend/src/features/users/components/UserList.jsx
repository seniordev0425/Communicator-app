/**
 * Shows available users and allows selecting an active conversation target.
 */
export default function UserList({ users, selectedUserId, unreadByUser, onSelectUser }) {
  return (
    <aside className="panel sidebar">
      <h2 className="panel-title">Chats</h2>
      {users.length === 0 && <p>No other users yet.</p>}
      <ul className="list">
        {users.map((user) => (
          <li key={user.id}>
            <button
              className={`user-item ${user.id === selectedUserId ? "selected" : ""}`}
              onClick={() => onSelectUser(user.id)}
            >
              <span className="user-row">
                <span className="user-main">
                  <span className="avatar">{user.username.slice(0, 1).toUpperCase()}</span>
                  <span>{user.username}</span>
                </span>
                <span className={`presence-badge ${user.isOnline ? "online" : "offline"}`}>
                  <span className="presence-dot" />
                  {user.isOnline ? "online" : "offline"}
                </span>
              </span>
              {(unreadByUser[user.id] ?? 0) > 0 && (
                <span className="unread-count">{unreadByUser[user.id]}</span>
              )}
            </button>
          </li>
        ))}
      </ul>
    </aside>
  );
}
