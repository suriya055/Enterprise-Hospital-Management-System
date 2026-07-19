using Hospital.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Hospital.IntegrationTests.Foundation;

public sealed class ConfigurationTests
{
    [Fact]
    public void DatabaseOptions_Should_Bind_From_Configuration()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:Provider"] = "PostgreSql",
                ["Database:ConnectionString"] = "Host=localhost",
            })
            .Build();

        DatabaseOptions options = configuration.GetSection(DatabaseOptions.SectionName).Get<DatabaseOptions>()!;

        Assert.Equal("PostgreSql", options.Provider);
        Assert.Equal("Host=localhost", options.ConnectionString);
    }
}
