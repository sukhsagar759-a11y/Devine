using CDX.SalaryPortal.Application.Abstractions;
using Microsoft.Extensions.Configuration;

namespace CDX.SalaryPortal.Infrastructure.Storage;

/// <summary>
/// Development-only storage that keeps payslip PDFs on the local filesystem.
/// In production this is replaced by an Azure Blob / S3 implementation that
/// issues short-lived SAS / pre-signed URLs. The interface is identical so the
/// rest of the app does not change.
/// </summary>
public class LocalDocumentStorage : IDocumentStorage
{
    private readonly string _root;
    private readonly TimeSpan _linkLifetime;

    public LocalDocumentStorage(IConfiguration config)
    {
        var configuredRoot = config["Storage:LocalRoot"];
        _root = string.IsNullOrWhiteSpace(configuredRoot)
            ? Path.Combine(Path.GetTempPath(), "cdx-salary-slips")
            : configuredRoot;
        _linkLifetime = TimeSpan.FromMinutes(
            config.GetValue("Storage:DownloadLinkMinutes", 5));
        Directory.CreateDirectory(_root);
    }

    public async Task<string> SaveAsync(
        string key, Stream content, string contentType, CancellationToken ct = default)
    {
        var path = ResolvePath(key);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await using var file = File.Create(path);
        await content.CopyToAsync(file, ct);
        return key;
    }

    public Task<(string Url, DateTime ExpiresAt)> GetDownloadUrlAsync(
        string key, CancellationToken ct = default)
    {
        // Placeholder link. A real adapter returns a signed Blob SAS / S3 URL.
        var expiresAt = DateTime.UtcNow.Add(_linkLifetime);
        var url = $"file://{ResolvePath(key)}";
        return Task.FromResult((url, expiresAt));
    }

    public Task<bool> ExistsAsync(string key, CancellationToken ct = default)
        => Task.FromResult(File.Exists(ResolvePath(key)));

    private string ResolvePath(string key)
    {
        var safeKey = key.Replace("..", string.Empty).TrimStart('/', '\\');
        return Path.Combine(_root, safeKey);
    }
}
