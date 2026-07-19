using System.IO;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Xunit;

namespace Hospital.UnitTests.Operations;

public class OperationsHealthCheckTests
{
    [Fact]
    public void HealthStatus_EvaluatesHealthyStatus()
    {
        // Arrange
        var entries = new Dictionary<string, HealthReportEntry>
        {
            {
                "postgresql",
                new HealthReportEntry(HealthStatus.Healthy, "PostgreSQL 16 connection operational", TimeSpan.FromMilliseconds(5), null, null)
            },
            {
                "redis",
                new HealthReportEntry(HealthStatus.Healthy, "Redis cache responsive", TimeSpan.FromMilliseconds(2), null, null)
            },
        };

        var report = new HealthReport(entries, TimeSpan.FromMilliseconds(7));

        // Assert
        Assert.Equal(HealthStatus.Healthy, report.Status);
        Assert.Equal(2, report.Entries.Count);
        Assert.True(report.Entries.ContainsKey("postgresql"));
        Assert.True(report.Entries.ContainsKey("redis"));
    }

    [Fact]
    public void BackupAndRestoreScripts_ExistInRepository()
    {
        // Arrange & Act
        string dir = AppContext.BaseDirectory;
        DirectoryInfo? current = new DirectoryInfo(dir);
        while (current != null && !File.Exists(Path.Combine(current.FullName, "docker-compose.yml")))
        {
            current = current.Parent;
        }

        Assert.NotNull(current);
        string repoRoot = current.FullName;

        string backupScriptPath = Path.Combine(repoRoot, "scripts", "backup_database.ps1");
        string restoreScriptPath = Path.Combine(repoRoot, "scripts", "restore_database.ps1");
        string dockerComposePath = Path.Combine(repoRoot, "docker-compose.yml");
        string dockerfilePath = Path.Combine(repoRoot, "Dockerfile");

        // Assert
        Assert.True(File.Exists(backupScriptPath), $"Expected backup script at {backupScriptPath}");
        Assert.True(File.Exists(restoreScriptPath), $"Expected restore script at {restoreScriptPath}");
        Assert.True(File.Exists(dockerComposePath), $"Expected docker-compose at {dockerComposePath}");
        Assert.True(File.Exists(dockerfilePath), $"Expected Dockerfile at {dockerfilePath}");
    }
}
