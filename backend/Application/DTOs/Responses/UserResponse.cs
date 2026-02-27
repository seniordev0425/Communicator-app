namespace Backend.Application.DTOs.Responses;

public sealed record UserResponse(Guid Id, string Username, bool IsOnline);
