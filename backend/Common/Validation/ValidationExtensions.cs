using Backend.Application.DTOs.Responses;
using FluentValidation;

namespace Backend.Common.Validation;

public static class ValidationExtensions
{
    /// <summary>
    /// Executes FluentValidation and returns a single API-safe error payload when invalid.
    /// </summary>
    public static async Task<ErrorResponse?> ValidateAndGetErrorAsync<T>(
        this IValidator<T> validator,
        T request,
        CancellationToken cancellationToken = default)
    {
        var result = await validator.ValidateAsync(request, cancellationToken);
        if (result.IsValid)
        {
            return null;
        }

        return new ErrorResponse(string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));
    }
}
