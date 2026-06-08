namespace NaukriClone.Api.Services;

public class FileStorageService : Interfaces.IFileStorageService
{
    private readonly string _basePath;
    private readonly string _baseUrl;

    public FileStorageService(IConfiguration config)
    {
        _basePath = config["FileStorage:BasePath"] ?? "wwwroot/uploads";
        _baseUrl = config["FileStorage:BaseUrl"] ?? "/uploads";
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> SaveFileAsync(IFormFile file, string folder)
    {
        var dir = Path.Combine(_basePath, folder);
        Directory.CreateDirectory(dir);
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var path = Path.Combine(dir, fileName);
        await using var stream = File.Create(path);
        await file.CopyToAsync(stream);
        return $"{_baseUrl}/{folder}/{fileName}";
    }

    public async Task<(byte[] Content, string FileName, string ContentType)?> GetFileAsync(string url)
    {
        var relative = url.Replace(_baseUrl, "").TrimStart('/');
        var path = Path.Combine(_basePath, relative);
        if (!File.Exists(path)) return null;
        var bytes = await File.ReadAllBytesAsync(path);
        var ext = Path.GetExtension(path).ToLowerInvariant();
        var contentType = ext switch
        {
            ".pdf" => "application/pdf",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            _ => "application/octet-stream"
        };
        return (bytes, Path.GetFileName(path), contentType);
    }
}
