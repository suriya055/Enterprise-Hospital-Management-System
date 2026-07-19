using Hospital.SharedKernel.Results;

namespace Hospital.Application.Authentication.Abstractions;

public interface IPasswordPolicyService
{
    Result Validate(string password);
}
