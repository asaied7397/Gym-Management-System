using GymManagementSystem.Web.Services.Interfaces;

namespace GymManagementSystem.Web.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private readonly ILogger<AttachmentService> _logger;
        private static readonly HashSet<string> AllowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png"
        };
        private readonly IWebHostEnvironment _environment;
        public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }
        public bool DeleteFile(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
            {
                _logger.LogWarning("File name or folder name is null or empty.");
                return false;
            }
            var filePath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(filePath))
            {
                _logger.LogWarning("File {FilePath} does not exist.", filePath);
                return false;
            }
            try
            {
                File.Delete(filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the file.");
                return false;
            }
        }

        public (Stream? fileStream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
            {
                _logger.LogWarning("File name or folder name is null or empty.");
                return null;
            }
            var filePath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(filePath))
            {
                _logger.LogWarning("File {FilePath} does not exist.", filePath);
                return null;
            }
            try
            {
                var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                var contentType = Path.GetExtension(filePath) switch
                {
                    ".jpg" => "image/jpeg",
                    ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    _ => "application/octet-stream"
                };
                return (fileStream, contentType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while reading the file.");
                return null;
            }
        }

        public async Task<string?> UploadFileAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || fileStream.Length == 0 || !fileStream.CanRead)
            {
                _logger.LogWarning("File stream is null, empty, or unreadable.");
                return null;
            }

            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning("File size exceeds the maximum allowed size of {MaxFileSize} bytes.", MaxFileSize);
                return null;
            }

            var fileExtension = Path.GetExtension(fileName);
            if (!AllowedExtensions.Contains(fileExtension) || string.IsNullOrWhiteSpace(fileExtension))
            {
                _logger.LogWarning("File extension {FileExtension} is not allowed.", fileExtension);
                return null;
            }

            var uploadsFolder = GetFolderPath(folderName);
            var storedFileName = Guid.NewGuid().ToString() + fileExtension;
            var filePath = Path.Combine(uploadsFolder, storedFileName);
            try
            {
                await using (var fileStreamOutput = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    await fileStream.CopyToAsync(fileStreamOutput, ct);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while uploading the file.");
                return null;
            }
            return filePath;
        }

        private string GetFolderPath(string folderName)
        {
            var uploadsFolder = Path.Combine(_environment.ContentRootPath, folderName);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            return uploadsFolder;
        }
    }
}