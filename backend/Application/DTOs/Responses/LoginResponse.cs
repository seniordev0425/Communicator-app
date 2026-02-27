namespace Backend.Application.DTOs.Responses;

public sealed record LoginResponse(string Token, Guid UserId, string Username);
