using Hospital.Application.Authentication.Models;
using Hospital.Application.Authentication.Requests;
using Hospital.Application.Authentication.Responses;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Authentication.Services;

public interface IAuthenticationService
{
    Task<Result<AuthTokenResult>> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    Task<Result> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken);

    Task<Result<AuthTokenResult>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken);

    Task<Result> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken);

    Task<Result<ForgotPasswordResponse>> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken);

    Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken);

    Task<Result<IReadOnlyList<ActiveSessionDto>>> GetActiveSessionsAsync(Guid userAccountId, CancellationToken cancellationToken);

    Task<Result> RevokeSessionAsync(RevokeSessionRequest request, CancellationToken cancellationToken);

    Task<Result> LogoutAllDevicesAsync(Guid userAccountId, CancellationToken cancellationToken);
}
