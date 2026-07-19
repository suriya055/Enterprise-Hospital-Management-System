using FluentValidation;
using Hospital.Application.Authentication.Requests;

namespace Hospital.Application.Authentication.Validation;

public sealed class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenRequestValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().MinimumLength(32);
        RuleFor(x => x.DeviceName).NotEmpty().MaximumLength(128);
        RuleFor(x => x.IpAddress).NotEmpty().MaximumLength(64);
    }
}
