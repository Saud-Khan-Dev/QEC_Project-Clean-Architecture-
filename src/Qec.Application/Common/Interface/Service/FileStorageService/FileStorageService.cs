namespace Qec.Application.Common.Interface.Service.FileStorageService;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(byte[] content, string fileName, string folderName);
}