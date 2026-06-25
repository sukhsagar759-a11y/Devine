namespace CDX.SalaryPortal.Application.Abstractions;

/// <summary>
/// Abstraction over private object storage (Azure Blob / S3). Implementations
/// must never expose objects publicly; access is granted via short-lived URLs.
/// </summary>
public interface IDocumentStorage
{
    Task<string> SaveAsync(string key, Stream content, string contentType, CancellationToken ct = default);

    /// <summary>Returns a short-lived, authorized URL for downloading the object.</summary>
    Task<(string Url, DateTime ExpiresAt)> GetDownloadUrlAsync(string key, CancellationToken ct = default);

    Task<bool> ExistsAsync(string key, CancellationToken ct = default);
}
