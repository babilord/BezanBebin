using Amazon.S3.Model;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace BezanBebinApi.Core.GlobalService.Contract;

public interface IS3ServiceAws
{
    string DetectMimeType(FileInfo fileInfo);
    Task<PutObjectResponse> UploadFileAsync(string key, IFormFile file);
    Task<PutObjectResponse> UploadFileWithFilepathAsync(string key, string path);
    Task<bool> DeleteFileAsync(string key);
    Task<string> GetUrlFile(string key);
}

