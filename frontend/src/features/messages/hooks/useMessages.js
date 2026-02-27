import { useCallback, useEffect, useRef, useState } from "react";
import { fetchInbox, fetchThread, sendMessageApi } from "../api/messagesApi";
import { createClientMessageId, loadQueue, persistQueue } from "../services/offlineQueueService";

/**
 * Manages inbox, active thread, sending, and offline queue synchronization.
 */
export function useMessages({ token, auth, selectedUserId, selectedUser }) {
  const [inbox, setInbox] = useState([]);
  const [conversation, setConversation] = useState([]);
  const [queue, setQueue] = useState(() => loadQueue());
  const [messageText, setMessageText] = useState("");
  const [unreadByUser, setUnreadByUser] = useState({});
  const [incomingAlert, setIncomingAlert] = useState("");
  const hasInitializedInbox = useRef(false);
  const lastProcessedInboxId = useRef(0);

  useEffect(() => {
    persistQueue(queue);
  }, [queue]);

  const loadInbox = useCallback(async () => {
    if (!token) return;
    const data = await fetchInbox(token);
    setInbox(data);

    const maxInboxId = data.reduce((max, message) => Math.max(max, message.id), 0);
    if (!hasInitializedInbox.current) {
      hasInitializedInbox.current = true;
      lastProcessedInboxId.current = maxInboxId;
      return;
    }

    const newMessages = data.filter((message) => message.id > lastProcessedInboxId.current);
    if (newMessages.length === 0) {
      lastProcessedInboxId.current = maxInboxId;
      return;
    }

    setUnreadByUser((current) => {
      const next = { ...current };
      for (const message of newMessages) {
        if (message.fromUserId !== selectedUserId) {
          next[message.fromUserId] = (next[message.fromUserId] ?? 0) + 1;
        }
      }
      return next;
    });

    const latestUnread = [...newMessages].reverse().find((message) => message.fromUserId !== selectedUserId);
    if (latestUnread) {
      setIncomingAlert(`New message from ${latestUnread.fromUsername}`);
    }

    lastProcessedInboxId.current = maxInboxId;
  }, [token, selectedUserId]);

  useEffect(() => {
    if (!selectedUserId) return;
    setUnreadByUser((current) => ({ ...current, [selectedUserId]: 0 }));
  }, [selectedUserId]);

  const loadConversation = useCallback(async () => {
    if (!token || !selectedUserId) return;
    const data = await fetchThread(token, selectedUserId);
    setConversation(data);
  }, [token, selectedUserId]);

  const flushQueue = useCallback(async () => {
    if (!token || !navigator.onLine || queue.length === 0) return;

    const pending = [...queue];
    const failed = [];

    for (const item of pending) {
      try {
        await sendMessageApi(token, {
          toUserId: item.toUserId,
          content: item.content,
          clientMessageId: item.clientMessageId,
        });
      } catch {
        failed.push(item);
      }
    }

    setQueue(failed);
  }, [queue, token]);

  const sendMessage = useCallback(async () => {
    if (!selectedUserId || !messageText.trim()) {
      return { enqueued: false };
    }

    const queued = {
      toUserId: selectedUserId,
      content: messageText.trim(),
      clientMessageId: createClientMessageId(),
      queuedAtUtc: new Date().toISOString(),
      fromUserId: auth.userId,
      fromUsername: auth.username,
    };

    setMessageText("");
    setConversation((current) => [
      ...current,
      {
        id: `pending-${queued.clientMessageId}`,
        fromUserId: auth.userId,
        fromUsername: auth.username,
        toUserId: selectedUserId,
        toUsername: selectedUser?.username ?? "Unknown",
        content: queued.content,
        sentAtUtc: queued.queuedAtUtc,
        clientMessageId: queued.clientMessageId,
        isPending: true,
      },
    ]);

    if (!navigator.onLine) {
      setQueue((current) => [...current, queued]);
      return { enqueued: true };
    }

    try {
      await sendMessageApi(token, {
        toUserId: queued.toUserId,
        content: queued.content,
        clientMessageId: queued.clientMessageId,
      });
      await loadConversation();
      await loadInbox();
      return { enqueued: false };
    } catch {
      setQueue((current) => [...current, queued]);
      return { enqueued: true };
    }
  }, [auth, selectedUserId, selectedUser, messageText, token, loadConversation, loadInbox]);

  const resetMessages = useCallback(() => {
    setInbox([]);
    setConversation([]);
    setMessageText("");
    setUnreadByUser({});
    setIncomingAlert("");
    hasInitializedInbox.current = false;
    lastProcessedInboxId.current = 0;
  }, []);

  return {
    inbox,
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
  };
}
