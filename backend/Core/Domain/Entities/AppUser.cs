namespace Backend.Core.Domain.Entities;

public sealed record AppUser(
    Guid Id,
    string Username,
    string PasswordHashBase64,
    string PasswordSaltBase64);
