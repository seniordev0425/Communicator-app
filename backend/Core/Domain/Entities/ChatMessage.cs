namespace Backend.Core.Domain.Entities;

public sealed record ChatMessage(
    long Id,
    Guid FromUserId,
    string FromUsername,
    Guid ToUserId,
    string ToUsername,
    string Content,
    DateTime SentAtUtc,
    string ClientMessageId);
