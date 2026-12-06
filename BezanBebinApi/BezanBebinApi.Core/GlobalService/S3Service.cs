using Minio;
using Minio.DataModel.Args;
using System.Reactive.Linq;
using Minio.DataModel.Response;
using System.IO;
using Minio.DataModel;
using BezanBebinApi.Core.GlobalService.Contract;
using System.Threading.Tasks;
using BezanBebinApi.Core.Services;
using Microsoft.AspNetCore.Http;
using System;

public class S3Service : IS3Service
{
    private readonly IMinioClient _minioClient;

    public S3Service(IMinioClient minioClient)
    {
        _minioClient = minioClient;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key">ex : folder/key for upload to folder or key only for upload to root</param>
    /// <param name="file"></param>
    /// <returns></returns>
    public async Task<PutObjectResponse> UploadFileAsync(string key, IFormFile file)
    {
        try
        {
            using (var fileStream = file.OpenReadStream())
            {
                string fileName = $"{key}{Path.GetExtension(file.FileName)}";
                PutObjectArgs args = new PutObjectArgs()
                    .WithBucket($"{AppSettings.s3Bucket}")
                    .WithObject(fileName)
                    .WithStreamData(fileStream)
                    .WithObjectSize(fileStream.Length)
                    .WithContentType(file.ContentType);

                var uploadResult = await _minioClient.PutObjectAsync(args).ConfigureAwait(false);
                return uploadResult;
            }
        }
        catch (Exception ex)
        {

            throw;
        }

    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key">ex : folder/key for upload to folder or key only for upload to root</param>
    /// <param name="file"></param>
    /// <returns></returns>
    public async Task<PutObjectResponse> UploadFileWithFilepathAsync(string key, string path)
    {
        try
        {
            string fileName = $"{key}{Path.GetExtension(path)}";
            PutObjectArgs args = new PutObjectArgs()
                .WithBucket($"{AppSettings.s3Bucket}")
                .WithObject(fileName)
                .WithFileName(path);

            var uploadResult = await _minioClient.PutObjectAsync(args).ConfigureAwait(false);
            return uploadResult;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<System.IO.Stream> DownloadFileAsync(string key)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key">ex : folder/key for get from folder or key only for get from root</param>
    /// <returns></returns>
    public async Task<string> ListObjectsAsync(string key)
    {
        string file = null;
        try
        {
            var expiry = TimeSpan.FromMinutes(10);
            file = await _minioClient.PresignedGetObjectAsync(new PresignedGetObjectArgs()
                .WithBucket(AppSettings.s3Bucket)
                .WithObject(key)
                .WithExpiry(expiry.Minutes));
        }
        catch (Exception ex)
        {
            throw;
        }
        return file;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key">ex : folder/key for get from folder or key only for get from root</param>
    /// <returns></returns>
    public async Task<string> GetUrlFile(string key)
    {
        var expiry = TimeSpan.FromMinutes(10);
        var file = await _minioClient.PresignedGetObjectAsync(new PresignedGetObjectArgs()
            .WithBucket(AppSettings.s3Bucket)
            .WithObject(key)
            .WithExpiry(expiry.Minutes)).ConfigureAwait(false);

        return file.ToString().Split('?')[0];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key">ex : folder/key for delete from folder or key only for delete from root</param>
    /// <returns></returns>
    public async Task<bool> DeleteFileAsync(string key)
    {
        try
        {
            await _minioClient.RemoveObjectAsync(new RemoveObjectArgs().WithBucket(AppSettings.s3Bucket).WithObject(key)).ConfigureAwait(false);
            return true;
        }
        catch (Exception)
        { }
        return false;
    }
}