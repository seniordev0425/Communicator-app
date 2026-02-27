/**
 * Shows a compact list of inbound messages.
 */
export default function InboxPanel({ inbox }) {
  return (
    <aside className="panel">
      <h2>Inbox</h2>
      <ul className="list">
        {inbox.map((msg) => (
          <li key={msg.id}>
            <strong>{msg.fromUsername}:</strong> {msg.content}
          </li>
        ))}
      </ul>
    </aside>
  );
}
