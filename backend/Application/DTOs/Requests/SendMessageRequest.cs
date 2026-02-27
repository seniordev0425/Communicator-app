namespace Backend.Application.DTOs.Requests;

public sealed record SendMessageRequest(Guid ToUserId, string Content, string? ClientMessageId);
