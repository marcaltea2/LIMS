using Applications.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _basePath;
        private readonly string _baseUrl;

        public LocalFileStorageService(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _basePath = Path.Combine(environment.WebRootPath, "uploads");  // ← use WebRootPath
            _baseUrl = "/uploads";
        }

        public async Task<string> UploadAsync(Stream fileStream, string fileName, string folder)
        {
            var uniqueName = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
            var directory = Path.Combine(_basePath, folder);

            Directory.CreateDirectory(directory);

            var fullPath = Path.Combine(directory, uniqueName);
            await using var fs = File.Create(fullPath);
            await fileStream.CopyToAsync(fs);

            return $"{_baseUrl}/{folder}/{uniqueName}";
        }

        public Task DeleteAsync(string filePath)
        {
            var fullPath = Path.Combine(_basePath, filePath.TrimStart('/').Replace("uploads/", ""));

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.CompletedTask;
        }
    }
}
