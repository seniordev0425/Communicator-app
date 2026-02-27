using Backend.Application.DTOs.Requests;
using Backend.Application.DTOs.Responses;

namespace Backend.Core.Services;

public interface IAuthService
{
    (bool Success, string? Error) Register(RegisterRequest request);
    LoginResponse? Login(LoginRequest request);
}
