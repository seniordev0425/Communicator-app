import { useEffect, useState } from "react";
import AuthForm from "./features/auth/components/AuthForm";
import { useAuth } from "./features/auth/hooks/useAuth";
import { useUsers } from "./features/users/hooks/useUsers";
import { useMessages } from "./features/messages/hooks/useMessages";
import UserList from "./features/users/components/UserList";
import ConversationPanel from "./features/messages/components/ConversationPanel";

/**
 * Composes app-level features and coordinates high-level polling/session flows.
 */
export default function App() {
  const [status, setStatus] = useState("");
  const [isOnline, setIsOnline] = useState(navigator.onLine);

  const { auth, token, register, login, logout, setAuth } = useAuth(setStatus);
  const { users, selectedUserId, selectedUser, setSelectedUserId, loadUsers, resetUsers } = useUsers(token);
  const {
    conversation,
    queue,
    messageText,
    unreadByUser,
    incomingAlert,
    setIncomingAlert,
    setMessageText,
    loadInbox,
    loadConversation,
    flushQueue,
    sendMessage,
    resetMessages,
  } = useMessages({
    token,
    auth: auth ?? { userId: "", username: "" },
    selectedUserId,
    selectedUser,
  });

  // Registers online/offline listeners for UI status only.
  useEffect(() => {
    const onOnline = () => setIsOnline(true);
    const onOffline = () => setIsOnline(false);
    window.addEventListener("online", onOnline);
    window.addEventListener("offline", onOffline);
    return () => {
      window.removeEventListener("online", onOnline);
      window.removeEventListener("offline", onOffline);
    };
  }, []);

  // Polls users/messages and flushes queued sends while authenticated.
  useEffect(() => {
    if (!token) return;

    const run = async () => {
      try {
        await Promise.all([loadUsers(), loadInbox(), loadConversation(), flushQueue()]);
      } catch (error) {
        setStatus(error.message ?? "Failed to sync app state.");
      }
    };

    run();
    const intervalId = setInterval(run, 2000);
    return () => clearInterval(intervalId);
  }, [token, loadUsers, loadInbox, loadConversation, flushQueue]);

  useEffect(() => {
    if (!incomingAlert) return;
    const timeoutId = setTimeout(() => setIncomingAlert(""), 3500);
    return () => clearTimeout(timeoutId);
  }, [incomingAlert, setIncomingAlert]);

  // Handles registration flow and user feedback banner.
  const handleRegister = async (username, password) => {
    setStatus("");
    try {
      await register(username, password);
      setStatus("Registration successful. You can log in now.");
    } catch (error) {
      setStatus(error.message);
    }
  };

  // Handles login flow and user feedback banner.
  const handleLogin = async (username, password) => {
    setStatus("");
    try {
      await login(username, password);
    } catch (error) {
      setStatus(error.message);
    }
  };

  // Clears auth/session and resets feature state.
  const handleLogout = () => {
    logout();
    resetUsers();
    resetMessages();
  };

  // Delegates send action to messages hook and surfaces queue status.
  const handleSendMessage = async (event) => {
    event.preventDefault();
    const result = await sendMessage();
    if (result.enqueued) {
      setStatus("Offline: message queued and will sync automatically.");
    }
  };

  if (!auth) {
    return <AuthForm onRegister={handleRegister} onLogin={handleLogin} status={status} />;
  }

  return (
    <main>
      <header className="topbar app-shell">
        <strong className="app-title">Communicator</strong>
        <span className="app-meta">
          {auth.username} • {isOnline ? "Online" : "Offline"} • Queue: {queue.length}
        </span>
        <button onClick={handleLogout}>Logout</button>
      </header>

      {status && <p className="status global-status">{status}</p>}
      {incomingAlert && <p className="incoming-alert">{incomingAlert}</p>}

      <section className="layout">
        <UserList
          users={users}
          selectedUserId={selectedUserId}
          unreadByUser={unreadByUser}
          onSelectUser={setSelectedUserId}
        />
        <ConversationPanel
          selectedUser={selectedUser}
          conversation={conversation}
          currentUserId={auth.userId}
          messageText={messageText}
          onMessageChange={setMessageText}
          onSendMessage={handleSendMessage}
        />
      </section>
    </main>
  );
}
