

namespace GymManagmentSystem.PLL.Services.Attachment.Interface
{
    public interface IAttachmentService
    {
        public Task<string?> UploadAsync(Stream FileStream, string FileName, string FolderName);
        bool DeleteAsync(string FileName, string FolderName);
        (Stream stream, string ContentType)? GetFile(string FileName, string FolderName);
    }
}
