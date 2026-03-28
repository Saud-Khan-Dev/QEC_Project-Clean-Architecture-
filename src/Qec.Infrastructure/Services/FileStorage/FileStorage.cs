using Microsoft.AspNetCore.Hosting;
using Qec.Application.Common.Interface.Service.FileStorageService;

namespace Qec.Infrastructure.Services.FileStorage;

public class FileStorageService(IWebHostEnvironment env) : IFileStorageService
{
  public async Task<string> SaveFileAsync(byte[] content, string fileName, string folderName)
  {
    var uploadsPath = Path.Combine(
        env.WebRootPath,
        "Uploads",
        folderName
    );

    if (!Directory.Exists(uploadsPath))
      Directory.CreateDirectory(uploadsPath);

    var uniqueFileName = $"{Guid.NewGuid()}{fileName}";
    var filePath = Path.Combine(uploadsPath, uniqueFileName);

    await File.WriteAllBytesAsync(filePath, content);

    // Return URL-friendly path
    return Path.Combine("Uploads", folderName, uniqueFileName).Replace("\\", "/");
  }
}