namespace Requests.Shared.FileStorage
{
    public interface IFileStorageRepository
    {
        Task<byte[]?> GetFileAsync(string filePath);
        Task<string> SaveFileAsync(string fileName, byte[] content, CancellationToken cancellationToken = default);
        Task<string> SaveFileAsync(string fileName, string contentBase64, CancellationToken cancellationToken = default);
        Task<string> SaveFileAsync(string fileName, Stream stream, CancellationToken cancellationToken = default);
        bool Exists(string filePath);
        FileStream? GetFileStreamAsync(string filePath);
    }
}