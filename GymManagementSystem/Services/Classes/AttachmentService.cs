using GymManagementSystem.Services.Interfaces;

namespace GymManagementSystem.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        public AttachmentService(IWebHostEnvironment env)
        {
            this._env = env;
        }
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];
        private readonly IWebHostEnvironment _env;
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null;
            if (fileStream.Length > MaxFileSize) return null;
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension)) return null;

            var  uploadsFolderPath = GetFolderPath(folderName);
            Directory.CreateDirectory(uploadsFolderPath);

            var storedFileName = $"{Guid.NewGuid()}{extension}";

            var fileFullPath = Path.Combine(uploadsFolderPath, storedFileName);

            try
            {
                using var fs = new FileStream(fileFullPath, FileMode.Create, FileAccess.Write, FileShare.None);

                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return null;
            }
        }
        private string GetFolderPath(string folderName) 
        {
            return Path.Combine(_env.ContentRootPath, folderName);
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
                if (!File.Exists(fullPath)) return false;

                File.Delete(fullPath);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }

        public (Stream Stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;

            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(fullPath)) return null;

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch 
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"

            };
            var stream = new FileStream(fullPath, FileMode.Open,FileAccess.Read,FileShare.Read);
            return (stream, contentType);
        }
    }
}
