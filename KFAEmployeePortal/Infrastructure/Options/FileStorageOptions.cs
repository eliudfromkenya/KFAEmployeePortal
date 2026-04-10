namespace KFAEmployeePortal.Infrastructure.Options;

public sealed class FileStorageOptions
{
    public const string SectionName = "FileStorage";
    public string LocalRootPath { get; init; } = "App_Data/Uploads";
}

