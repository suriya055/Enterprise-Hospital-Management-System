using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.Authentication.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Hospital.IntegrationTests.Foundation;

public sealed class EndToEndLoginFlowTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> factory;

    public EndToEndLoginFlowTests(WebApplicationFactory<Program> factory)
    {
        this.factory = factory;
    }

    [Fact]
    public async Task Root_Endpoint_Returns_200_OK_With_API_Metadata()
    {
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        string content = await response.Content.ReadAsStringAsync();
        Assert.Contains("Enterprise Hospital Management System API", content, StringComparison.Ordinal);
        Assert.Contains("Online & Operational", content, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Health_Version_Endpoint_Returns_200_OK()
    {
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/health/version");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        string content = await response.Content.ReadAsStringAsync();
        Assert.Contains("Enterprise Hospital Management System API", content, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Login_With_Valid_Seeded_Credentials_Returns_200_OK_And_JWT_Tokens()
    {
        HttpClient client = factory.CreateClient();
        var payload = new
        {
            identifier = "admin@hospital.com",
            password = "Admin@123",
            deviceName = "IntegrationTestHost",
            rememberMe = false
        };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/auth/login", payload);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AuthTokenResult? result = await response.Content.ReadFromJsonAsync<AuthTokenResult>();

        Assert.NotNull(result);
        Assert.NotEmpty(result.AccessToken);
        Assert.NotEmpty(result.RefreshToken);
        Assert.NotEqual(Guid.Empty, result.UserAccountId);
        Assert.NotEqual(Guid.Empty, result.SessionId);
    }

    [Fact]
    public async Task Login_With_Invalid_Password_Returns_Error_Response()
    {
        HttpClient client = factory.CreateClient();
        var payload = new
        {
            identifier = "admin@hospital.com",
            password = "WrongPassword123!",
            deviceName = "IntegrationTestHost",
            rememberMe = false
        };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/auth/login", payload);

        Assert.False(response.IsSuccessStatusCode);
        Assert.True(response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.BadRequest);
    }
}
