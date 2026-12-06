using Microsoft.AspNetCore.Http;
using Minio.DataModel;
using Minio.DataModel.Response;
using System.IO;
using System.Threading.Tasks;

namespace BezanBebinApi.Core.GlobalService.Contract;

public interface IS3Service
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="key">ex : folder/key for upload to folder or key only for upload to root</param>
    /// <param name="file"></param>
    /// <returns></returns>
    Task<PutObjectResponse> UploadFileAsync(string key, IFormFile file);
    Task<PutObjectResponse> UploadFileWithFilepathAsync(string key, string path);
    Task<Stream> DownloadFileAsync(string key);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="key">ex : folder/key for get from folder or key only for get from root</param>
    /// <returns></returns>
    Task<string?> ListObjectsAsync(string key);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="key">ex : folder/key for get from folder or key only for get from root</param>
    /// <returns></returns>
    Task<string?> GetUrlFile(string key);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="key">ex : folder/key for delete from folder or key only for delete from root</param>
    /// <returns></returns>
    Task<bool> DeleteFileAsync(string key);
}

