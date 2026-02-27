/**
 * Renders the active conversation and message composer.
 */
export default function ConversationPanel({
  selectedUser,
  conversation,
  currentUserId,
  messageText,
  onMessageChange,
  onSendMessage,
}) {
  return (
    <section className="panel conversation-panel">
      <header className="conversation-header">
        <div className="conversation-title">
          <span className="avatar">{selectedUser ? selectedUser.username.slice(0, 1).toUpperCase() : "?"}</span>
          <h2>{selectedUser ? selectedUser.username : "Select a user"}</h2>
        </div>
      </header>
      <div className="messages">
        {conversation.length === 0 && <p className="empty-state">No messages yet.</p>}
        {conversation.map((msg) => (
          <article key={msg.id} className={`message-bubble ${msg.fromUserId === currentUserId ? "mine" : "theirs"}`}>
            <small>
              {msg.fromUsername} at {new Date(msg.sentAtUtc).toLocaleTimeString()}
              {msg.isPending ? " (pending)" : ""}
            </small>
            <p>{msg.content}</p>
          </article>
        ))}
      </div>

      <form onSubmit={onSendMessage} className="composer">
        <input
          value={messageText}
          onChange={(event) => onMessageChange(event.target.value)}
          placeholder={selectedUser ? "Type a message..." : "Select a user first"}
          disabled={!selectedUser}
        />
        <button type="submit" disabled={!selectedUser}>
          Send
        </button>
      </form>
    </section>
  );
}
