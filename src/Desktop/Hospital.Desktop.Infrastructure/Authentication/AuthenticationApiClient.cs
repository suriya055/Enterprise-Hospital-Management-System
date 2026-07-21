using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Hospital.Desktop.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace Hospital.Desktop.Infrastructure.Authentication;

public sealed class AuthenticationApiClient(HttpClient httpClient, IOptions<DesktopOptions> options) : IAuthenticationApiClient
{
    public async Task<AuthClientResult> LoginAsync(string identifier, string password, string deviceName, bool rememberMe, CancellationToken cancellationToken)
    {
        ConfigureBaseAddress();
        Serilog.Log.Information("[WPF-HttpClient] Sending POST /api/v1/auth/login to BaseAddress {BaseAddress}", httpClient.BaseAddress);
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("/api/v1/auth/login", new { identifier, password, deviceName, rememberMe }, cancellationToken);
        Serilog.Log.Information("[WPF-HttpClient] Received HTTP {StatusCode} response from API", response.StatusCode);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
        return (await response.Content.ReadFromJsonAsync<AuthClientResult>(cancellationToken))!;
    }

    public async Task<AuthClientResult> RefreshAsync(string refreshToken, string deviceName, CancellationToken cancellationToken)
    {
        ConfigureBaseAddress();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken, deviceName }, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
        return (await response.Content.ReadFromJsonAsync<AuthClientResult>(cancellationToken))!;
    }

    public async Task LogoutAsync(Guid sessionId, string refreshToken, CancellationToken cancellationToken)
    {
        ConfigureBaseAddress();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("/api/v1/auth/logout", new { sessionId, refreshToken }, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
    }

    public async Task ForgotPasswordAsync(string emailOrUsername, CancellationToken cancellationToken)
    {
        ConfigureBaseAddress();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("/api/v1/auth/forgot-password", new { emailOrUsername }, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
    }

    public async Task ResetPasswordAsync(string token, string newPassword, CancellationToken cancellationToken)
    {
        ConfigureBaseAddress();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("/api/v1/auth/reset-password", new { token, newPassword }, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
    }

    public async Task ChangePasswordAsync(string accessToken, string currentPassword, string newPassword, CancellationToken cancellationToken)
    {
        ConfigureBaseAddress();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/change-password");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Content = JsonContent.Create(new { currentPassword, newPassword });
        HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
    }

    private void ConfigureBaseAddress()
    {
        httpClient.BaseAddress ??= new Uri(options.Value.ApiBaseAddress);
    }

    private static async Task EnsureSuccessOrThrowAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            throw new InvalidOperationException("Invalid username or password.");
        }

        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetailsDto>(cancellationToken);
            if (!string.IsNullOrWhiteSpace(problem?.Detail))
            {
                throw new InvalidOperationException(problem.Detail);
            }

            if (!string.IsNullOrWhiteSpace(problem?.Title))
            {
                throw new InvalidOperationException(problem.Title);
            }
        }
        catch (System.Text.Json.JsonException)
        {
        }

        response.EnsureSuccessStatusCode();
    }

    private sealed record ProblemDetailsDto(string? Title, string? Detail, int? Status);
}
