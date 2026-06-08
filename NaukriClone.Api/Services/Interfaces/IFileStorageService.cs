namespace NaukriClone.Api.Services.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(IFormFile file, string folder);
    Task<(byte[] Content, string FileName, string ContentType)?> GetFileAsync(string url);
}
