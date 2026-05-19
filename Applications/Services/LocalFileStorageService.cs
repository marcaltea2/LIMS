using Applications.Interfaces;
using Microsoft.Extensions.Configuration;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _basePath;
    private readonly string _urlPrefix;

    public LocalFileStorageService(IConfiguration configuration)
    {
        _basePath = (configuration["FileStorage:FileServer"]
            ?? throw new InvalidOperationException("FileStorage:FileServer is not configured."))
            .TrimEnd('\\', '/');

        _urlPrefix = (configuration["FileStorage:UrlPrefix"]
            ?? throw new InvalidOperationException("FileStorage:UrlPrefix is not configured."))
            .TrimEnd('/');
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string folder)
    {
        var uniqueName = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
        var fullPath = Path.Combine(_basePath, folder, uniqueName);

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var fs = File.Create(fullPath);
        await fileStream.CopyToAsync(fs);

        return $"{_urlPrefix}/{folder}/{uniqueName}";
    }

    public Task DeleteAsync(string urlPath)
    {
        if (string.IsNullOrEmpty(urlPath)) return Task.CompletedTask;

        // Strip the URL prefix to get the relative path
        var relative = urlPath.Replace(_urlPrefix, "").TrimStart('/');
        var fullPath = Path.Combine(_basePath, relative.Replace('/', '\\'));

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }
}