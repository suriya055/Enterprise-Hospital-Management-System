namespace Hospital.Desktop.Infrastructure.Configuration;

public sealed class DesktopOptions
{
    public const string SectionName = "Desktop";

    public string ApiBaseAddress { get; init; } = "http://localhost:5000";

    public string DeploymentModel { get; init; } = "SelfHosted";
}
