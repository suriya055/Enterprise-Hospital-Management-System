using FluentValidation;
using Hospital.Application.Authentication.Abstractions;
using Hospital.Application.Authentication.Models;
using Hospital.Application.Authentication.Requests;
using Hospital.Application.Authentication.Responses;
using Hospital.Contracts.Time;
using Hospital.Domain.Authentication;
using Hospital.SharedKernel.Errors;
using Hospital.SharedKernel.Results;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Hospital.Application.Authentication.Services;

public sealed class AuthenticationService(
    IAuthenticationRepository repository,
    IPasswordHasher passwordHasher,
    ISecureTokenGenerator tokenGenerator,
    IJwtTokenService jwtTokenService,
    IPasswordPolicyService passwordPolicyService,
    IClock clock,
    IOptions<AuthenticationOptions> options,
    IEnumerable<IValidator<LoginRequest>> loginValidators,
    IEnumerable<IValidator<RefreshTokenRequest>> refreshValidators,
    IEnumerable<IValidator<ChangePasswordRequest>> changePasswordValidators,
    IEnumerable<IValidator<ForgotPasswordRequest>> forgotPasswordValidators,
    IEnumerable<IValidator<ResetPasswordRequest>> resetPasswordValidators,
    ILogger<AuthenticationService> logger) : IAuthenticationService
{
    public async Task<Result<AuthTokenResult>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        Result validation = await ValidateAsync(request, loginValidators, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<AuthTokenResult>.Failure(validation.Error);
        }

        DateTimeOffset now = clock.UtcNow;
        UserAccount? user = await repository.FindUserByIdentifierAsync(request.Identifier, cancellationToken);
        if (user is null || user.Credential is null || !user.IsActive)
        {
            await RecordLoginHistoryAsync(null, request, false, AuthenticationEventType.FailedLogin, cancellationToken);
            logger.LogWarning("Failed login for unknown or inactive account identifier {Identifier}.", request.Identifier);
            return Result<AuthTokenResult>.Failure(Error.Validation("Authentication.InvalidCredentials", "Invalid username or password."));
        }

        if (user.IsLocked(now))
        {
            logger.LogWarning("Locked account login blocked for user {UserAccountId}.", user.Id);
            return Result<AuthTokenResult>.Failure(Error.Forbidden("Authentication.AccountLocked", "Account is temporarily locked."));
        }

        if (!passwordHasher.VerifyPassword(request.Password, user.Credential.PasswordHash))
        {
            bool locked = user.RecordFailedLogin(options.Value.Lockout.FailedLoginThreshold, TimeSpan.FromMinutes(options.Value.Lockout.LockDurationMinutes), now);
            await RecordLoginHistoryAsync(user.Id, request, false, locked ? AuthenticationEventType.AccountLocked : AuthenticationEventType.FailedLogin, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            logger.LogWarning("Failed login for user {UserAccountId}. Locked: {Locked}.", user.Id, locked);
            return Result<AuthTokenResult>.Failure(Error.Validation("Authentication.InvalidCredentials", "Invalid username or password."));
        }

        user.RecordSuccessfulLogin(now);
        TimeSpan sessionDuration = request.RememberMe
            ? TimeSpan.FromDays(options.Value.Sessions.RememberMeDays)
            : TimeSpan.FromMinutes(options.Value.Sessions.SessionTimeoutMinutes);
        var session = new AuthenticationSession(user.Id, request.DeviceName, request.IpAddress, now.Add(sessionDuration), now);
        repository.AddSession(session);

        string refreshTokenValue = tokenGenerator.CreateToken();
        DateTimeOffset refreshExpiresAt = now.AddDays(options.Value.Sessions.RefreshTokenDays);
        var refreshToken = new RefreshToken(user.Id, session.Id, tokenGenerator.HashToken(refreshTokenValue), refreshExpiresAt, now);
        repository.AddRefreshToken(refreshToken);
        await RecordLoginHistoryAsync(user.Id, request, true, AuthenticationEventType.SuccessfulLogin, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Successful login for user {UserAccountId}, session {SessionId}.", user.Id, session.Id);
        return Result<AuthTokenResult>.Success(jwtTokenService.CreateTokenResult(user, session, refreshTokenValue, refreshExpiresAt));
    }

    public async Task<Result<AuthTokenResult>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        Result validation = await ValidateAsync(request, refreshValidators, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<AuthTokenResult>.Failure(validation.Error);
        }

        DateTimeOffset now = clock.UtcNow;
        string hash = tokenGenerator.HashToken(request.RefreshToken);
        RefreshToken? existing = await repository.FindRefreshTokenAsync(hash, cancellationToken);
        if (existing?.AuthenticationSession is null || existing.UserAccount is null || !existing.IsActive(now) || !existing.AuthenticationSession.IsActive(now))
        {
            logger.LogWarning("Refresh token rejected.");
            return Result<AuthTokenResult>.Failure(Error.Unauthorized("Authentication.InvalidRefreshToken", "Refresh token is invalid or expired."));
        }

        existing.AuthenticationSession.Touch(now);
        string replacementValue = tokenGenerator.CreateToken();
        DateTimeOffset replacementExpiresAt = now.AddDays(options.Value.Sessions.RefreshTokenDays);
        var replacement = new RefreshToken(existing.UserAccountId, existing.AuthenticationSessionId, tokenGenerator.HashToken(replacementValue), replacementExpiresAt, now);
        repository.AddRefreshToken(replacement);
        existing.Revoke(now, "Rotated", replacement.Id);
        repository.AddLoginHistory(new LoginHistory(existing.UserAccountId, existing.UserAccount.Username, AuthenticationEventType.TokenRefresh, true, request.IpAddress, request.DeviceName, now));
        await repository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Refresh token rotated for user {UserAccountId}, session {SessionId}.", existing.UserAccountId, existing.AuthenticationSessionId);
        return Result<AuthTokenResult>.Success(jwtTokenService.CreateTokenResult(existing.UserAccount, existing.AuthenticationSession, replacementValue, replacementExpiresAt));
    }

    public async Task<Result> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken)
    {
        DateTimeOffset now = clock.UtcNow;
        RefreshToken? token = await repository.FindRefreshTokenAsync(tokenGenerator.HashToken(request.RefreshToken), cancellationToken);
        if (token is not null)
        {
            token.Revoke(now, "Logout");
        }

        UserAccount? user = token is null ? null : await repository.FindUserByIdAsync(token.UserAccountId, cancellationToken);
        AuthenticationSession? session = user?.Sessions.FirstOrDefault(x => x.Id == request.SessionId);
        session?.Revoke(now, "Logout");
        repository.AddLoginHistory(new LoginHistory(user?.Id, user?.Username ?? string.Empty, AuthenticationEventType.Logout, true, string.Empty, string.Empty, now));
        await repository.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Logout completed for session {SessionId}.", request.SessionId);
        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        Result validation = await ValidateAsync(request, changePasswordValidators, cancellationToken);
        if (validation.IsFailure)
        {
            return validation;
        }

        Result policy = passwordPolicyService.Validate(request.NewPassword);
        if (policy.IsFailure)
        {
            return policy;
        }

        UserAccount? user = await repository.FindUserByIdAsync(request.UserAccountId, cancellationToken);
        if (user?.Credential is null || !passwordHasher.VerifyPassword(request.CurrentPassword, user.Credential.PasswordHash))
        {
            return Result.Failure(Error.Validation("Authentication.InvalidCurrentPassword", "Current password is invalid."));
        }

        DateTimeOffset now = clock.UtcNow;
        user.Credential.ChangePassword(passwordHasher.HashPassword(request.NewPassword), now);
        RevokeAllSessions(user, now, "Password changed");
        repository.AddLoginHistory(new LoginHistory(user.Id, user.Username, AuthenticationEventType.PasswordChange, true, string.Empty, string.Empty, now));
        await repository.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Password changed for user {UserAccountId}.", user.Id);
        return Result.Success();
    }

    public async Task<Result<ForgotPasswordResponse>> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        Result validation = await ValidateAsync(request, forgotPasswordValidators, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<ForgotPasswordResponse>.Failure(validation.Error);
        }

        DateTimeOffset now = clock.UtcNow;
        UserAccount? user = await repository.FindUserByIdentifierAsync(request.EmailOrUsername, cancellationToken);
        if (user is null || !user.IsActive)
        {
            logger.LogInformation("Password reset requested for non-disclosed identifier.");
            return Result<ForgotPasswordResponse>.Success(new ForgotPasswordResponse(true, null, null));
        }

        string token = tokenGenerator.CreateToken();
        DateTimeOffset expiresAt = now.AddMinutes(options.Value.Sessions.PasswordResetTokenMinutes);
        repository.AddPasswordResetToken(new PasswordResetToken(user.Id, tokenGenerator.HashToken(token), expiresAt, now));
        repository.AddLoginHistory(new LoginHistory(user.Id, user.Username, AuthenticationEventType.PasswordResetRequested, true, string.Empty, string.Empty, now));
        await repository.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Password reset requested for user {UserAccountId}.", user.Id);
        return Result<ForgotPasswordResponse>.Success(new ForgotPasswordResponse(true, token, expiresAt));
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        Result validation = await ValidateAsync(request, resetPasswordValidators, cancellationToken);
        if (validation.IsFailure)
        {
            return validation;
        }

        Result policy = passwordPolicyService.Validate(request.NewPassword);
        if (policy.IsFailure)
        {
            return policy;
        }

        DateTimeOffset now = clock.UtcNow;
        PasswordResetToken? token = await repository.FindPasswordResetTokenAsync(tokenGenerator.HashToken(request.Token), cancellationToken);
        if (token?.UserAccount?.Credential is null || !token.IsActive(now))
        {
            return Result.Failure(Error.Validation("Authentication.InvalidResetToken", "Password reset token is invalid or expired."));
        }

        token.MarkUsed(now);
        token.UserAccount.Credential.ChangePassword(passwordHasher.HashPassword(request.NewPassword), now);
        token.UserAccount.Unlock(now);
        RevokeAllSessions(token.UserAccount, now, "Password reset");
        repository.AddLoginHistory(new LoginHistory(token.UserAccountId, token.UserAccount.Username, AuthenticationEventType.PasswordResetCompleted, true, string.Empty, string.Empty, now));
        await repository.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Password reset completed for user {UserAccountId}.", token.UserAccountId);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<ActiveSessionDto>>> GetActiveSessionsAsync(Guid userAccountId, CancellationToken cancellationToken)
    {
        List<AuthenticationSession> sessions = await repository.GetActiveSessionsAsync(userAccountId, clock.UtcNow, cancellationToken);
        return Result<IReadOnlyList<ActiveSessionDto>>.Success(sessions
            .Select(x => new ActiveSessionDto(x.Id, x.DeviceName, x.IpAddress, x.CreatedAt, x.LastSeenAt, x.ExpiresAt))
            .ToList());
    }

    public async Task<Result> RevokeSessionAsync(RevokeSessionRequest request, CancellationToken cancellationToken)
    {
        UserAccount? user = await repository.FindUserByIdAsync(request.UserAccountId, cancellationToken);
        AuthenticationSession? session = user?.Sessions.FirstOrDefault(x => x.Id == request.SessionId);
        if (session is null)
        {
            return Result.Failure(Error.NotFound("Authentication.SessionNotFound", "Session was not found."));
        }

        DateTimeOffset now = clock.UtcNow;
        session.Revoke(now, request.Reason);
        foreach (RefreshToken token in session.RefreshTokens.Where(x => x.IsActive(now)))
        {
            token.Revoke(now, "Session revoked");
        }

        repository.AddLoginHistory(new LoginHistory(request.UserAccountId, user!.Username, AuthenticationEventType.SessionRevoked, true, string.Empty, session.DeviceName, now));
        await repository.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Session {SessionId} revoked for user {UserAccountId}.", request.SessionId, request.UserAccountId);
        return Result.Success();
    }

    public async Task<Result> LogoutAllDevicesAsync(Guid userAccountId, CancellationToken cancellationToken)
    {
        UserAccount? user = await repository.FindUserByIdAsync(userAccountId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(Error.NotFound("Authentication.UserNotFound", "User account was not found."));
        }

        DateTimeOffset now = clock.UtcNow;
        RevokeAllSessions(user, now, "Logout all devices");
        repository.AddLoginHistory(new LoginHistory(user.Id, user.Username, AuthenticationEventType.SessionRevoked, true, string.Empty, string.Empty, now));
        await repository.SaveChangesAsync(cancellationToken);
        logger.LogInformation("All sessions revoked for user {UserAccountId}.", userAccountId);
        return Result.Success();
    }

    private async Task RecordLoginHistoryAsync(Guid? userId, LoginRequest request, bool succeeded, AuthenticationEventType eventType, CancellationToken cancellationToken)
    {
        repository.AddLoginHistory(new LoginHistory(userId, request.Identifier, eventType, succeeded, request.IpAddress, request.DeviceName, clock.UtcNow));
        await Task.CompletedTask;
    }

    private static void RevokeAllSessions(UserAccount user, DateTimeOffset now, string reason)
    {
        foreach (AuthenticationSession session in user.Sessions.Where(x => x.IsActive(now)))
        {
            session.Revoke(now, reason);
            foreach (RefreshToken token in session.RefreshTokens.Where(x => x.IsActive(now)))
            {
                token.Revoke(now, reason);
            }
        }
    }

    private static async Task<Result> ValidateAsync<T>(T request, IEnumerable<IValidator<T>> validators, CancellationToken cancellationToken)
    {
        foreach (IValidator<T> validator in validators)
        {
            FluentValidation.Results.ValidationResult validation = await validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                string message = validation.Errors[0].ErrorMessage;
                return Result.Failure(Error.Validation("Validation.Failed", message));
            }
        }

        return Result.Success();
    }
}
