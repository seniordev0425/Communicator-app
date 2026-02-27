using System.Collections.Concurrent;
using Backend.Core.Domain.Entities;

namespace Backend.Infrastructure.Data;

public sealed class InMemoryMessageRepository : IMessageRepository
{
    private readonly ConcurrentDictionary<long, ChatMessage> _messages = new();
    private readonly ConcurrentDictionary<string, ChatMessage> _dedupe = new();
    private long _idCounter;

    /// <summary>
    /// Returns an existing message that matches sender and client message id.
    /// </summary>
    public ChatMessage? GetByClientMessageId(Guid senderId, string clientMessageId)
    {
        var key = BuildDedupeKey(senderId, clientMessageId);
        return _dedupe.TryGetValue(key, out var message) ? message : null;
    }

    /// <summary>
    /// Stores a message and updates deduplication index.
    /// </summary>
    public ChatMessage Save(ChatMessage message)
    {
        var dedupeKey = BuildDedupeKey(message.FromUserId, message.ClientMessageId);
        _dedupe[dedupeKey] = message;
        _messages[message.Id] = message;
        return message;
    }

    /// <summary>
    /// Generates the next monotonic message id.
    /// </summary>
    public long NextId() => Interlocked.Increment(ref _idCounter);

    /// <summary>
    /// Returns all messages currently in memory.
    /// </summary>
    public IReadOnlyCollection<ChatMessage> GetAll() => _messages.Values.ToArray();

    /// <summary>
    /// Builds a sender-scoped idempotency key.
    /// </summary>
    private static string BuildDedupeKey(Guid senderId, string clientMessageId) => $"{senderId}:{clientMessageId}";
}
