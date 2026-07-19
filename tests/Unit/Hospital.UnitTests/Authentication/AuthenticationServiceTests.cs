using Hospital.Application.Authentication.Abstractions;
using Hospital.Application.Authentication.Models;
using Hospital.Application.Authentication.Requests;
using Hospital.Application.Authentication.Responses;
using Hospital.Application.Authentication.Services;
using Hospital.Contracts.Time;
using Hospital.Domain.Authentication;
using Hospital.SharedKernel.Results;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;

namespace Hospital.UnitTests.Authentication;

/// <summary>
/// Mock-based unit tests for AuthenticationService core flows.
/// </summary>
public sealed class AuthenticationServiceTests
{
    private readonly IAuthenticationRepository repository = Substitute.For<IAuthenticationRepository>();
    private readonly IPasswordHasher passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly ISecureTokenGenerator tokenGenerator = Substitute.For<ISecureTokenGenerator>();
    private readonly IJwtTokenService jwtTokenService = Substitute.For<IJwtTokenService>();
    private readonly IPasswordPolicyService passwordPolicyService = Substitute.For<IPasswordPolicyService>();
    private readonly IClock clock = Substitute.For<IClock>();

    private static AuthenticationOptions DefaultOptions() => new()
    {
        Lockout = new LockoutOptions { FailedLoginThreshold = 5, LockDurationMinutes = 15 },
        Sessions = new SessionOptions
        {
            SessionTimeoutMinutes = 480,
            RememberMeDays = 30,
            RefreshTokenDays = 7,
            PasswordResetTokenMinutes = 15,
        },
    };

    private AuthenticationService CreateService()
    {
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);
        tokenGenerator.CreateToken().Returns("secure-random-token");
        tokenGenerator.HashToken(Arg.Any<string>()).Returns("hashed-token");

        return new AuthenticationService(
            repository,
            passwordHasher,
            tokenGenerator,
            jwtTokenService,
            passwordPolicyService,
            clock,
            Options.Create(DefaultOptions()),
            [],
            [],
            [],
            [],
            [],
            NullLogger<AuthenticationService>.Instance);
    }

    [Fact]
    public async Task LoginAsync_ReturnsFailure_WhenUserNotFound()
    {
        AuthenticationService service = CreateService();
        repository.FindUserByIdentifierAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((UserAccount?)null);

        var request = new LoginRequest("unknown@hospital.com", "Password1!", "PC-01", "127.0.0.1", false);
        Result<AuthTokenResult> result = await service.LoginAsync(request, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Contains("Invalid", result.Error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task LoginAsync_ReturnsFailure_WhenPasswordIncorrect()
    {
        AuthenticationService service = CreateService();
        DateTimeOffset now = clock.UtcNow;
        var user = new UserAccount("test@hospital.com", "testuser", now);
        var credential = new UserCredential(user.Id, "hashed-password", now);
        user.AttachCredential(credential, now);

        repository.FindUserByIdentifierAsync("testuser", Arg.Any<CancellationToken>())
            .Returns(user);
        passwordHasher.VerifyPassword("wrong-password", Arg.Any<string>()).Returns(false);

        var request = new LoginRequest("testuser", "wrong-password", "PC-01", "127.0.0.1", false);
        Result<AuthTokenResult> result = await service.LoginAsync(request, CancellationToken.None);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task LoginAsync_ReturnsSuccess_WhenCredentialsValid()
    {
        AuthenticationService service = CreateService();
        DateTimeOffset now = clock.UtcNow;
        var user = new UserAccount("test@hospital.com", "testuser", now);
        var credential = new UserCredential(user.Id, "hashed-password", now);
        user.AttachCredential(credential, now);

        repository.FindUserByIdentifierAsync("testuser", Arg.Any<CancellationToken>())
            .Returns(user);
        passwordHasher.VerifyPassword("CorrectP@ss1!", Arg.Any<string>()).Returns(true);
        jwtTokenService.CreateTokenResult(
            Arg.Any<UserAccount>(),
            Arg.Any<AuthenticationSession>(),
            Arg.Any<string>(),
            Arg.Any<DateTimeOffset>())
            .Returns(new AuthTokenResult(
                user.Id,
                Guid.NewGuid(),
                "access-token",
                DateTimeOffset.UtcNow.AddHours(1),
                "refresh-token",
                DateTimeOffset.UtcNow.AddDays(7)));

        var request = new LoginRequest("testuser", "CorrectP@ss1!", "PC-01", "127.0.0.1", false);
        Result<AuthTokenResult> result = await service.LoginAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value.AccessToken);
    }

    [Fact]
    public async Task ForgotPasswordAsync_AlwaysReturnsSuccess_EvenWhenUserNotFound()
    {
        AuthenticationService service = CreateService();
        repository.FindUserByIdentifierAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((UserAccount?)null);

        var request = new ForgotPasswordRequest("notexist@hospital.com");
        Result<ForgotPasswordResponse> result = await service.ForgotPasswordAsync(request, CancellationToken.None);

        // Enumeration defence: always returns success
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task LogoutAllDevicesAsync_ReturnsNotFound_WhenUserNotFound()
    {
        AuthenticationService service = CreateService();
        repository.FindUserByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((UserAccount?)null);

        Result result = await service.LogoutAllDevicesAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Authentication.UserNotFound", result.Error.Code);
    }
}
