

using GymManagmentSystem.PLL.Services.Attachment.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace GymManagmentSystem.PLL.Services.Attachment.Classes;

public class AttachmentService : IAttachmentService
{
    private readonly long _MaxFileSize = 5 * 1024 * 1024; // 5MB
    private readonly ILogger<AttachmentService> logger;
    private readonly IWebHostEnvironment _env;

    public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment env)
    {
        this.logger = logger;
        _env = env;
    }

    private readonly string[] _allowedExtensions = { ".png", ".jpg", ".jpeg" };
    public async Task<string?> UploadAsync(Stream FileStream, string FileName, string FolderName)
    {
        if (FileStream == null || !FileStream.CanRead) return null;
        if (FileStream.Length == 0) return null;
        if(FileStream.Length > _MaxFileSize)
        {
            logger.LogError($"File Rejected : File To Large {FileStream.Length} Bytes");
            return null;
        }
        var extension = Path.GetExtension(FileName).ToLowerInvariant();
        if(string.IsNullOrEmpty(extension) || !_allowedExtensions.Contains(extension))
        {
            logger.LogError($"File Rejected : File Extension Not Allowed {extension}");
            return null;
        }
        var UploadedFolder = Path.Combine(_env.WebRootPath,FolderName);
        Directory.CreateDirectory(UploadedFolder);
        var StoredFileName = $"{Guid.NewGuid()}_{FileName}";
        var filePath = Path.Combine(UploadedFolder, StoredFileName);
        try
        {
            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            await FileStream.CopyToAsync(fs);
            return StoredFileName;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"failed To Upload File {FileName}");
            return null;
        }
    }

    public bool DeleteAsync(string FileName, string FolderName)
    {
        var FullPath = Path.Combine(_env.WebRootPath, FolderName, FileName);    
        try
        {
            if (!File.Exists(FullPath)) return false;
            File.Delete(FullPath);
            return true;
        }
        catch(Exception ex)
        {
            logger.LogError(ex, $"failed To Delete File {FileName}");
            return false;
        }
    }

    public (Stream stream, string ContentType)? GetFile(string FileName, string FolderName)
    {
        if(string.IsNullOrWhiteSpace(FileName) || string.IsNullOrWhiteSpace(FolderName)) return null;
        var FullPath = Path.Combine(_env.WebRootPath, FolderName, FileName);
        if(!File.Exists(FullPath)) return null;
        var stream = new FileStream(FullPath, FileMode.Open, FileAccess.Read);
        var extension = Path.GetExtension(FullPath);
        var contentType = extension switch
        {
            ".png" => "Image/png",
            "jpg" or "jpeg" => "Image/jpeg",
            _ => "Application/octet-stream" // Binary Data
        };
        return (stream, contentType);

    }
}
