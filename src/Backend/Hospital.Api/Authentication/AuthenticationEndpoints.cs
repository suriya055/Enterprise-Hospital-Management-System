using System.Security.Claims;
using Hospital.Application.Authentication.Models;
using Hospital.Application.Authentication.Requests;
using Hospital.Application.Authentication.Services;
using Hospital.SharedKernel.Errors;
using Hospital.SharedKernel.Results;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Api.Authentication;

/// <summary>
/// Maps all authentication REST endpoints under /api/v1/auth.
/// </summary>
public static class AuthenticationEndpoints
{
    public static IEndpointRouteBuilder MapAuthenticationEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/auth").WithTags("Authentication");

        group.MapPost("/login", async (
            [FromBody] LoginApiRequest request,
            HttpContext context,
            [FromServices] IAuthenticationService service,
            CancellationToken cancellationToken) =>
        {
            var command = new LoginRequest(
                request.Identifier,
                request.Password,
                request.DeviceName,
                GetIpAddress(context),
                request.RememberMe);

            Result<AuthTokenResult> result = await service.LoginAsync(command, cancellationToken);
            return ToResult(result);
        })
        .WithName("Login")
        .WithSummary("Authenticate with username/email and password")
        .Produces<AuthTokenResult>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .AllowAnonymous();

        group.MapPost("/refresh", async (
            [FromBody] RefreshApiRequest request,
            HttpContext context,
            [FromServices] IAuthenticationService service,
            CancellationToken cancellationToken) =>
        {
            var command = new RefreshTokenRequest(
                request.RefreshToken,
                request.DeviceName,
                GetIpAddress(context));

            Result<AuthTokenResult> result = await service.RefreshTokenAsync(command, cancellationToken);
            return ToResult(result);
        })
        .WithName("RefreshToken")
        .WithSummary("Rotate a refresh token and obtain a new access token")
        .Produces<AuthTokenResult>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .AllowAnonymous();

        group.MapPost("/logout", async (
            [FromBody] LogoutApiRequest request,
            [FromServices] IAuthenticationService service,
            CancellationToken cancellationToken) =>
        {
            Result result = await service.LogoutAsync(
                new LogoutRequest(request.SessionId, request.RefreshToken),
                cancellationToken);
            return ToResult(result);
        })
        .WithName("Logout")
        .WithSummary("Logout from the current session and revoke the refresh token")
        .Produces(StatusCodes.Status200OK)
        .AllowAnonymous();

        group.MapPost("/forgot-password", async (
            [FromBody] ForgotPasswordRequest request,
            [FromServices] IAuthenticationService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.ForgotPasswordAsync(request, cancellationToken);
            return ToResult(result);
        })
        .WithName("ForgotPassword")
        .WithSummary("Request a password reset token (always returns 200 to prevent enumeration)")
        .Produces(StatusCodes.Status200OK)
        .AllowAnonymous();

        group.MapPost("/reset-password", async (
            [FromBody] ResetPasswordRequest request,
            [FromServices] IAuthenticationService service,
            CancellationToken cancellationToken) =>
        {
            Result result = await service.ResetPasswordAsync(request, cancellationToken);
            return ToResult(result);
        })
        .WithName("ResetPassword")
        .WithSummary("Complete a password reset using the one-time token")
        .Produces(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .AllowAnonymous();

        group.MapPost("/change-password", async (
            [FromBody] ChangePasswordApiRequest request,
            ClaimsPrincipal principal,
            [FromServices] IAuthenticationService service,
            CancellationToken cancellationToken) =>
        {
            Guid userAccountId = GetUserAccountId(principal);
            Result result = await service.ChangePasswordAsync(
                new ChangePasswordRequest(userAccountId, request.CurrentPassword, request.NewPassword),
                cancellationToken);
            return ToResult(result);
        })
        .WithName("ChangePassword")
        .WithSummary("Change the authenticated user's password (revokes all sessions)")
        .Produces(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization();

        group.MapGet("/sessions", async (
            ClaimsPrincipal principal,
            [FromServices] IAuthenticationService service,
            CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<ActiveSessionDto>> result =
                await service.GetActiveSessionsAsync(GetUserAccountId(principal), cancellationToken);
            return ToResult(result);
        })
        .WithName("GetActiveSessions")
        .WithSummary("List all active sessions for the authenticated user")
        .Produces<IReadOnlyList<ActiveSessionDto>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization();

        group.MapPost("/sessions/{sessionId:guid}/revoke", async (
            Guid sessionId,
            ClaimsPrincipal principal,
            [FromServices] IAuthenticationService service,
            CancellationToken cancellationToken) =>
        {
            Result result = await service.RevokeSessionAsync(
                new RevokeSessionRequest(GetUserAccountId(principal), sessionId, "Manual revocation"),
                cancellationToken);
            return ToResult(result);
        })
        .WithName("RevokeSession")
        .WithSummary("Revoke a specific session by ID")
        .Produces(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization();

        group.MapPost("/logout-all", async (
            ClaimsPrincipal principal,
            [FromServices] IAuthenticationService service,
            CancellationToken cancellationToken) =>
        {
            Result result = await service.LogoutAllDevicesAsync(GetUserAccountId(principal), cancellationToken);
            return ToResult(result);
        })
        .WithName("LogoutAllDevices")
        .WithSummary("Revoke all active sessions for the authenticated user")
        .Produces(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization();

        return app;
    }

    private static Guid GetUserAccountId(ClaimsPrincipal principal)
    {
        string? value = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        return Guid.TryParse(value, out Guid id)
            ? id
            : throw new InvalidOperationException("Authenticated user identifier is missing or invalid.");
    }

    private static string GetIpAddress(HttpContext context)
    {
        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }

    private static IResult ToResult(Result result)
    {
        return result.IsSuccess ? Results.Ok() : ToProblem(result.Error);
    }

    private static IResult ToResult<T>(Result<T> result)
    {
        return result.IsSuccess ? Results.Ok(result.Value) : ToProblem(result.Error);
    }

    private static IResult ToProblem(Error error)
    {
        int status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        };

        return Results.Problem(error.Message, statusCode: status, title: error.Code);
    }
}

/// <summary>Request DTO for the login endpoint.</summary>
public sealed record LoginApiRequest(string Identifier, string Password, string DeviceName, bool RememberMe);

/// <summary>Request DTO for the token-refresh endpoint.</summary>
public sealed record RefreshApiRequest(string RefreshToken, string DeviceName);

/// <summary>Request DTO for the logout endpoint.</summary>
public sealed record LogoutApiRequest(Guid SessionId, string RefreshToken);

/// <summary>Request DTO for the change-password endpoint (authenticated).</summary>
public sealed record ChangePasswordApiRequest(string CurrentPassword, string NewPassword);
