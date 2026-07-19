using FluentValidation;
using Hospital.Application.Authentication.Requests;

namespace Hospital.Application.Authentication.Validation;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Identifier).NotEmpty().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty();
        RuleFor(x => x.DeviceName).NotEmpty().MaximumLength(128);
        RuleFor(x => x.IpAddress).NotEmpty().MaximumLength(64);
    }
}
