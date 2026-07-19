namespace Hospital.Desktop.Infrastructure.Configuration;

public sealed class DesktopOptions
{
    public const string SectionName = "Desktop";

    public string ApiBaseAddress { get; init; } = "https://localhost:7211";

    public string DeploymentModel { get; init; } = "SelfHosted";
}
