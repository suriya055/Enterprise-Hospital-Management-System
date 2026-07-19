using Hospital.Application.Employee.Abstractions;

namespace Hospital.Infrastructure.Employee.Storage;

public sealed class LocalFileStorageProvider : IFileStorageProvider
{
    private readonly string baseStoragePath;

    public LocalFileStorageProvider()
    {
        baseStoragePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Storage", "EmployeeDocuments");
        if (!Directory.Exists(baseStoragePath))
        {
            Directory.CreateDirectory(baseStoragePath);
        }
    }

    public async Task<string> SaveFileAsync(Stream fileStream, string fileName, string category, CancellationToken cancellationToken = default)
    {
        string categoryPath = Path.Combine(baseStoragePath, category);
        if (!Directory.Exists(categoryPath))
        {
            Directory.CreateDirectory(categoryPath);
        }

        string fileExtension = Path.GetExtension(fileName);
        string uniqueFileName = $"{Guid.NewGuid():N}{fileExtension}";
        string fullPath = Path.Combine(categoryPath, uniqueFileName);

        using (FileStream targetStream = File.Create(fullPath))
        {
            await fileStream.CopyToAsync(targetStream, cancellationToken);
        }

        return Path.Combine(category, uniqueFileName);
    }

    public Task<Stream?> GetFileStreamAsync(string fileStorageKey, CancellationToken cancellationToken = default)
    {
        string fullPath = Path.Combine(baseStoragePath, fileStorageKey);
        if (!File.Exists(fullPath))
        {
            return Task.FromResult<Stream?>(null);
        }

        Stream stream = File.OpenRead(fullPath);
        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteFileAsync(string fileStorageKey, CancellationToken cancellationToken = default)
    {
        string fullPath = Path.Combine(baseStoragePath, fileStorageKey);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}
