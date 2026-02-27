using Backend.Application.DTOs.Requests;
using Backend.Application.DTOs.Responses;
using Backend.Common.Validation;
using Backend.Core.Services;
using FluentValidation;

namespace Backend.Api.Endpoints;

public static class AuthEndpoints
{
    /// <summary>
    /// Registers authentication routes and their rate-limiting policy.
    /// </summary>
    public static RouteGroupBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").RequireRateLimiting("auth");

        group.MapPost("/register", RegisterAsync);
        group.MapPost("/login", LoginAsync);

        return group;
    }

    /// <summary>
    /// Validates and creates a new user account.
    /// </summary>
    private static async Task<IResult> RegisterAsync(
        RegisterRequest request,
        IValidator<RegisterRequest> validator,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var validationError = await validator.ValidateAndGetErrorAsync(request, cancellationToken);
        if (validationError is not null)
        {
            return Results.BadRequest(validationError);
        }

        var result = authService.Register(request);
        return result.Success
            ? Results.Ok(new { message = "Registered successfully." })
            : Results.Conflict(new ErrorResponse(result.Error ?? "Registration failed."));
    }

    /// <summary>
    /// Validates credentials and returns an access token on success.
    /// </summary>
    private static async Task<IResult> LoginAsync(
        LoginRequest request,
        IValidator<LoginRequest> validator,
        IAuthService authService,
        CancellationToken cancellationToken)
    {
        var validationError = await validator.ValidateAndGetErrorAsync(request, cancellationToken);
        if (validationError is not null)
        {
            return Results.BadRequest(validationError);
        }

        var response = authService.Login(request);
        return response is null ? Results.Unauthorized() : Results.Ok(response);
    }
}
