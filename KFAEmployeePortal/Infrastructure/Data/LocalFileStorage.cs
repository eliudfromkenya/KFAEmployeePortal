using KFAEmployeePortal.Application.Documents;
using KFAEmployeePortal.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace KFAEmployeePortal.Infrastructure.Documents;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly FileStorageOptions options;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".png", ".jpg", ".jpeg", ".txt"
    };

    public LocalFileStorage(IOptions<FileStorageOptions> options)
    {
        this.options = options.Value;
    }

    public async Task<string> SaveAsync(Stream content, string originalFileName, CancellationToken cancellationToken = default)
    {
        var root = Path.GetFullPath(options.LocalRootPath);
        Directory.CreateDirectory(root);

        var ext = Path.GetExtension(originalFileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
        {
            throw new InvalidOperationException("File type is not allowed.");
        }
        var fileName = $"{Guid.NewGuid():N}{ext}";
        var path = Path.Combine(root, fileName);

        await using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
        await content.CopyToAsync(file, cancellationToken);
        return fileName;
    }

    public Task<Stream> OpenReadAsync(string storagePath, CancellationToken cancellationToken = default)
    {
        var root = Path.GetFullPath(options.LocalRootPath);
        var path = Path.Combine(root, storagePath);
        Stream s = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true);
        return Task.FromResult(s);
    }
}
