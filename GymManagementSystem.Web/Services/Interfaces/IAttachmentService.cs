namespace GymManagementSystem.Web.Services.Interfaces
{
    public interface IAttachmentService
    {
        Task<string?> UploadFileAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);
        bool DeleteFile(string fileName, string folderName);
        (Stream? fileStream, string contentType)? GetFile(string fileName, string folderName);
    }
}