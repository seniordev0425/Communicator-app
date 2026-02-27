using Backend.Application.DTOs.Requests;
using Backend.Application.DTOs.Responses;
using Backend.Core.Domain.Entities;
using Backend.Infrastructure.Data;

namespace Backend.Core.Services;

public sealed class MessageService : IMessageService
{
    private readonly IUserRepository _users;
    private readonly IMessageRepository _messages;

    public MessageService(IUserRepository users, IMessageRepository messages)
    {
        _users = users;
        _messages = messages;
    }

    /// <summary>
    /// Sends a message with idempotency support through client message id.
    /// </summary>
    public (bool Success, string? Error, MessageResponse? Message) Send(Guid senderId, SendMessageRequest request)
    {
        if (!_users.TryGetById(senderId, out var fromUser) || fromUser is null || !_users.TryGetById(request.ToUserId, out var toUser) || toUser is null)
        {
            return (false, "Invalid sender or recipient.", null);
        }

        var normalizedContent = request.Content.Trim();
        var clientMessageId = string.IsNullOrWhiteSpace(request.ClientMessageId)
            ? Guid.NewGuid().ToString("N")
            : request.ClientMessageId.Trim();

        var existing = _messages.GetByClientMessageId(senderId, clientMessageId);
        if (existing is not null)
        {
            return (true, null, ToResponse(existing));
        }

        var message = new ChatMessage(
            Id: _messages.NextId(),
            FromUserId: fromUser.Id,
            FromUsername: fromUser.Username,
            ToUserId: toUser.Id,
            ToUsername: toUser.Username,
            Content: normalizedContent,
            SentAtUtc: DateTime.UtcNow,
            ClientMessageId: clientMessageId);

        _messages.Save(message);
        return (true, null, ToResponse(message));
    }

    /// <summary>
    /// Gets inbound messages for a user, optionally after a known message id.
    /// </summary>
    public IReadOnlyCollection<MessageResponse> GetInbox(Guid currentUserId, long? sinceId)
    {
        return _messages.GetAll()
            .Where(m => m.ToUserId == currentUserId && (!sinceId.HasValue || m.Id > sinceId.Value))
            .OrderBy(m => m.Id)
            .Select(ToResponse)
            .ToArray();
    }

    /// <summary>
    /// Gets a two-way conversation thread between two users.
    /// </summary>
    public IReadOnlyCollection<MessageResponse> GetThread(Guid currentUserId, Guid otherUserId, long? sinceId)
    {
        return _messages.GetAll()
            .Where(m =>
                ((m.FromUserId == currentUserId && m.ToUserId == otherUserId) ||
                 (m.FromUserId == otherUserId && m.ToUserId == currentUserId)) &&
                (!sinceId.HasValue || m.Id > sinceId.Value))
            .OrderBy(m => m.Id)
            .Select(ToResponse)
            .ToArray();
    }

    /// <summary>
    /// Maps domain message entity into API response shape.
    /// </summary>
    private static MessageResponse ToResponse(ChatMessage message) =>
        new(
            message.Id,
            message.FromUserId,
            message.FromUsername,
            message.ToUserId,
            message.ToUsername,
            message.Content,
            message.SentAtUtc,
            message.ClientMessageId);
}
