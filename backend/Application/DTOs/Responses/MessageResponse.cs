namespace Backend.Application.DTOs.Responses;

public sealed record MessageResponse(
    long Id,
    Guid FromUserId,
    string FromUsername,
    Guid ToUserId,
    string ToUsername,
    string Content,
    DateTime SentAtUtc,
    string ClientMessageId);
