using Hospital.Application.Authentication.Abstractions;
using Hospital.Application.Authentication.Models;
using Hospital.SharedKernel.Errors;
using Hospital.SharedKernel.Results;
using Microsoft.Extensions.Options;

namespace Hospital.Application.Authentication.Services;

public sealed class PasswordPolicyService(IOptions<AuthenticationOptions> options) : IPasswordPolicyService
{
    public Result Validate(string password)
    {
        PasswordPolicyOptions policy = options.Value.PasswordPolicy;

        if (password.Length < policy.MinimumLength)
        {
            return Result.Failure(Error.Validation("Password.TooShort", $"Password must be at least {policy.MinimumLength} characters."));
        }

        if (policy.RequireUppercase && !password.Any(char.IsUpper))
        {
            return Result.Failure(Error.Validation("Password.UppercaseRequired", "Password must contain an uppercase letter."));
        }

        if (policy.RequireLowercase && !password.Any(char.IsLower))
        {
            return Result.Failure(Error.Validation("Password.LowercaseRequired", "Password must contain a lowercase letter."));
        }

        if (policy.RequireNumber && !password.Any(char.IsDigit))
        {
            return Result.Failure(Error.Validation("Password.NumberRequired", "Password must contain a number."));
        }

        if (policy.RequireSpecialCharacter && password.All(char.IsLetterOrDigit))
        {
            return Result.Failure(Error.Validation("Password.SpecialRequired", "Password must contain a special character."));
        }

        return Result.Success();
    }
}
