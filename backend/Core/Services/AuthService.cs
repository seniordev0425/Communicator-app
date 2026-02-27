using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Backend.Application.DTOs.Requests;
using Backend.Application.DTOs.Responses;
using Backend.Core.Domain.Entities;
using Backend.Infrastructure.Configuration;
using Backend.Infrastructure.Data;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Backend.Core.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly JwtSettings _jwt;
    private readonly SymmetricSecurityKey _signingKey;

    public AuthService(IUserRepository users, IOptions<JwtSettings> jwtOptions)
    {
        _users = users;
        _jwt = jwtOptions.Value;
        _signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
    }

    /// <summary>
    /// Creates a new account when the username does not already exist.
    /// </summary>
    public (bool Success, string? Error) Register(RegisterRequest request)
    {
        if (_users.UsernameExists(request.Username))
        {
            return (false, "Username already exists.");
        }

        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(request.Password),
            salt,
            100_000,
            HashAlgorithmName.SHA256,
            32);

        var user = new AppUser(
            Guid.NewGuid(),
            request.Username.Trim(),
            Convert.ToBase64String(hash),
            Convert.ToBase64String(salt));

        return _users.Add(user)
            ? (true, null)
            : (false, "Username already exists.");
    }

    /// <summary>
    /// Verifies credentials and returns JWT details when valid.
    /// </summary>
    public LoginResponse? Login(LoginRequest request)
    {
        if (!_users.TryGetByUsername(request.Username, out var user) || user is null)
        {
            return null;
        }

        var salt = Convert.FromBase64String(user.PasswordSaltBase64);
        var attemptedHash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(request.Password),
            salt,
            100_000,
            HashAlgorithmName.SHA256,
            32);
        var expectedHash = Convert.FromBase64String(user.PasswordHashBase64);

        if (!CryptographicOperations.FixedTimeEquals(attemptedHash, expectedHash))
        {
            return null;
        }

        var token = CreateJwt(user);
        return new LoginResponse(token, user.Id, user.Username);
    }

    /// <summary>
    /// Creates a signed JWT token for the authenticated user.
    /// </summary>
    private string CreateJwt(AppUser user)
    {
        var credentials = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username)
        };

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(_jwt.ExpiryHours),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
