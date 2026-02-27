using Backend.Application.DTOs.Requests;
using FluentValidation;

namespace Backend.Application.Validators;

public sealed class SendMessageRequestValidator : AbstractValidator<SendMessageRequest>
{
    /// <summary>
    /// Configures validation rules for outbound message requests.
    /// </summary>
    public SendMessageRequestValidator()
    {
        RuleFor(x => x.ToUserId)
            .NotEmpty();

        RuleFor(x => x.Content)
            .NotEmpty()
            .MaximumLength(1000);

        RuleFor(x => x.ClientMessageId)
            .MaximumLength(100);
    }
}
