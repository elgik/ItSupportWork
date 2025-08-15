using Microsoft.Extensions.Configuration;
using System.Runtime.Versioning;
using System.Security.Principal;

namespace Requests.Shared.FileStorage
{
    [SupportedOSPlatform("windows")]
    public class FileStorageRepository(IConfiguration configuration) : IFileStorageRepository
    {        
        // 3GB
        private const long FILE_UPLOAD_LIMIT_IN_BYTES = 3_221_225_472;

        private readonly bool _useRealStorage = bool.Parse(configuration.GetSection("UseRealFileStorage").Value ?? bool.FalseString);
        private readonly string _rootPath = configuration.GetSection("KrostFileStoragePath").Value ?? throw new InvalidOperationException();

        public async Task<string> SaveFileAsync(string fileName, string contentBase64, CancellationToken cancellationToken = default)
            => await SaveFileAsync(fileName, Convert.FromBase64String(contentBase64), cancellationToken);

        public async Task<string> SaveFileAsync(string fileName, byte[] content, CancellationToken cancellationToken = default)
            => await SaveFileAsync(fileName, new MemoryStream(content), cancellationToken);

        public async Task<string> SaveFileAsync(string fileName, Stream stream, CancellationToken cancellationToken = default)
        {
            if (!_useRealStorage)
            {
                return @$"\\fake\{Guid.NewGuid()}";
            }

            ThrowIfFileTooBig(stream.Length);

            var filePath = GetNewFilePath(fileName);

            using var login = ImpersonateLogin.LoginAsPhotoBank();
            await WindowsIdentity.RunImpersonatedAsync(login.Identity.AccessToken, async () =>
            {
                using var fileStream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write);
                await stream.CopyToAsync(fileStream, cancellationToken);
            });

            return filePath;
        }

        public async Task<byte[]?> GetFileAsync(string filePath)
        {
            using var login = ImpersonateLogin.LoginAsPhotoBank();
            return await WindowsIdentity.RunImpersonatedAsync(login.Identity.AccessToken, async () => File.Exists(filePath)
                ? await File.ReadAllBytesAsync(filePath)
                : null);
        }

        public FileStream? GetFileStreamAsync(string filePath)
        {
            using var login = ImpersonateLogin.LoginAsPhotoBank();
            return WindowsIdentity.RunImpersonated(login.Identity.AccessToken, () => File.Exists(filePath)
                ? File.OpenRead(filePath)
                : null);
        }

        public bool Exists(string filePath)
        {
            using var login = ImpersonateLogin.LoginAsPhotoBank();
            return WindowsIdentity.RunImpersonated(login.Identity.AccessToken, () => File.Exists(filePath));
        }

        private static void ThrowIfFileTooBig(long contentLength)
        {
            var fileSizeInMb = contentLength / Math.Pow(1024, 2);
            if (fileSizeInMb > FILE_UPLOAD_LIMIT_IN_BYTES)
            {
                throw new InvalidOperationException("Слишком большой файл. Файл не может быть больше 3ГБ");
            }
        }

        private string GetFolderToSave()
        {
            var now = DateTime.Now;
            var path = @$"{_rootPath}\{now.Year}\{now.Month:00}\{now.Day:00}\";

            using var login = ImpersonateLogin.LoginAsPhotoBank();
            WindowsIdentity.RunImpersonated(login.Identity.AccessToken, () =>
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
            });

            return path;
        }

        private string GetNewFilePath(string fileName)
        {
            var folderToSave = GetFolderToSave();
            var extension = Path.GetExtension(fileName);

            return $"{folderToSave}{Guid.NewGuid()}{extension}";
        }
    }
}
