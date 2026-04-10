namespace KFAEmployeePortal.Infrastructure.Options;

public sealed class AdminBootstrapOptions
{
    public const string SectionName = "AdminBootstrap";

    public bool Enabled { get; init; }
    public string UserName { get; init; } = "admin";
    public string InitialPassword { get; init; } = string.Empty;
    public string[] Roles { get; init; } = [];
}

