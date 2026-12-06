using Amazon.S3.Model;
using Amazon.S3;
using Minio.DataModel.Args;
using Amazon.Runtime;
using BezanBebinApi.Core.GlobalService.Contract;
using BezanBebinApi.Core.Services;
using System.Collections.Generic;
using System.IO;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

public class S3ServiceAws : IS3ServiceAws
{
    private readonly IAmazonS3 _s3Client;

    public S3ServiceAws()
    {

        AmazonS3Config config = new AmazonS3Config()
        {
            ServiceURL = AppSettings.s3ApiHost,
            ForcePathStyle = true,
            //UseHttp = true,
        };
        //config.ServiceURL = AppSettings.s3ApiHost;
        //config.DisableS3ExpressSessionAuth = false;
        var credentials = new BasicAWSCredentials(AppSettings.s3AccessKey, AppSettings.s3SecretKey);
        _s3Client = new AmazonS3Client(credentials, config);
        //_s3Client = new AmazonS3Client(AppSettings.s3AccessKey, AppSettings.s3SecretKey, config);
    }

    private static readonly Dictionary<string, string> _mimeTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "FFD8FF", "image/jpeg" },
        { "89504E47", "image/png" },
        { "47494638", "image/gif" },
        { "424D", "image/bmp" },
        { "49492A00", "image/tiff" },
        { "4D4D002A", "image/tiff" },
        { "47494639", "image/gif" },
        { "25504446", "application/pdf" },
        { "25215053", "application/postscript" },
        { "504B0304", "application/zip" },
        { "52617221", "application/x-rar-compressed" },
        { "57415645", "audio/wav" },
        { "41564920", "video/x-msvideo" },
        { "000001BA", "video/mpeg" },
        { "3C21444F", "text/html" },
        { "68746D6C3E", "text/html" },
        { "3C737667", "image/svg+xml" },
        { "46726F6D3A", "message/rfc822" },
        { "CFAD12F0", "application/vnd.ms-excel" },
        { "D0CF11E0", "application/vnd.ms-word" },
        { "5374616E64617264204A", "application/json" },
        { "7B0D0A7D", "application/json" },
        { "7B22", "application/json" },
        { "FF575043", "audio/x-ms-wma" },
        { "4D546864", "audio/midi" },
        { "6D6F6F76", "video/quicktime" },
        { "FFFB", "audio/mp3" },
        { "494433", "audio/mp3" },
        { "4D5A", "application/x-msdownload" },
        { "504B4C495445", "application/vnd.android.package-archive" },
        { "23212F62696E2F", "text/x-shellscript" },
        { "04000000", "application/x-mspowerpoint" },
        { "2550524F4752", "application/x-tcl" },
        { "2354686973", "text/plain" },
        { "2153544152542D6F660A", "application/x-tex" },
        { "2525454F46", "application/x-tex" },
        { "2E646F63756D656E74", "application/x-document" },
        { "2520455053462D332E30", "application/postscript" },
        { "252150532D41646F6265", "application/postscript" },
        { "494E204D454D4F5259", "application/x-sql" },
        { "2367656D2076657273696F6E", "application/x-ruby" },
        { "23646566696E652056657273696F6E", "application/x-ruby" },
        { "232047454D41544F52", "application/x-ruby" },
        { "23204B4559776F726473", "application/x-ruby" },
        { "23204072657175697265", "application/x-ruby" },
        { "232040656E645F72657175697265", "application/x-ruby" },
        { "232040726571756972655F6F725F6C6F6164", "application/x-ruby" },
        { "232040656E645F726571756972655F6F725F6C6F6164", "application/x-ruby" },
        { "2320406C6F6164", "application/x-ruby" },
        { "232040656E645F6C6F6164", "application/x-ruby" },
        { "232040696E636C756465", "application/x-ruby" },
        { "232040656E645F696E636C756465", "application/x-ruby" },
        { "23204070726570656E64", "application/x-ruby" },
        { "232040656E645F70726570656E64", "application/x-ruby" },
        { "23204061667465725F6C6F6164", "application/x-ruby" },
        { "232040656E645F61667465725F6C6F6164", "application/x-ruby" },
        { "2320406265666F72655F6C6F6164", "application/x-ruby" },
        { "232040656E645F6265666F72655F6C6F6164", "application/x-ruby" },
        { "23204061726F756E645F6C6F6164", "application/x-ruby" },
        { "232040656E645F61726F756E645F6C6F6164", "application/x-ruby" },
        { "232040636F6E666967757265", "application/x-ruby" },
        { "232040656E645F636F6E666967757265", "application/x-ruby" },
        { "232040696E697469616C697A65", "application/x-ruby" },
        { "232040656E645F696E697469616C697A65", "application/x-ruby" }
    };


    public string DetectMimeType(FileInfo fileInfo)
    {
        using (var fileStream = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read))
        {
            var buffer = new byte[4]; // Adjust the size based on the largest signature
            fileStream.Read(buffer, 0, buffer.Length);

            var hex = BitConverter.ToString(buffer).Replace("-", "");
            foreach (var signature in _mimeTypes.Keys)
            {
                if (hex.StartsWith(signature))
                {
                    return _mimeTypes[signature];
                }
            }
        }

        return "application/octet-stream"; // Default to binary stream if no match is found
    }

    public async Task<PutObjectResponse> UploadFileAsync(string key, IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File is empty");
            }

            using (var fileStream = file.OpenReadStream())
            {
                /*string fileName = $"{key}{Path.GetExtension(file.FileName)}";
                PutObjectArgs args = new PutObjectArgs()
                    .WithBucket($"{AppSettings.s3Bucket}")
                    .WithObject(fileName)
                    .WithStreamData(fileStream)
                    .WithObjectSize(fileStream.Length)
                    .WithContentType(file.ContentType);

                var uploadResult = await _minioClient.PutObjectAsync(args).ConfigureAwait(false);
                return uploadResult;*/

                var putRequest = new PutObjectRequest
                {
                    BucketName = $"{AppSettings.s3Bucket}",
                    Key = key,
                    InputStream = fileStream,
                    ContentType = file.ContentType
                };
                var status = await _s3Client.PutObjectAsync(putRequest);
                var setPermissionRequest = new PutACLRequest
                {
                    BucketName = $"{AppSettings.s3Bucket}",
                    Key = key,
                    CannedACL = S3CannedACL.PublicRead
                };

                await _s3Client.PutACLAsync(setPermissionRequest);

                return status;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public async Task<PutObjectResponse> UploadFileWithFilepathAsync(string key, string path)
    {
        try
        {
            FileInfo fileInfo = new FileInfo(path);

            using (var fileStream = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read))
            {

                var putRequest = new PutObjectRequest
                {
                    BucketName = $"{AppSettings.s3Bucket}",
                    Key = key,
                    InputStream = fileStream,
                    ContentType = DetectMimeType(fileInfo)
                };
                var status = await _s3Client.PutObjectAsync(putRequest);
                var setPermissionRequest = new PutACLRequest
                {
                    BucketName = $"{AppSettings.s3Bucket}",
                    Key = key,
                    CannedACL = S3CannedACL.PublicRead
                };

                await _s3Client.PutACLAsync(setPermissionRequest);

                return status;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
    public async Task<bool> DeleteFileAsync(string key)
    {
        try
        {
            var deleteRequest = new DeleteObjectRequest
            {
                BucketName = AppSettings.s3Bucket,
                Key = key
            };
            await _s3Client.DeleteObjectAsync(deleteRequest);
            return true;
        }
        catch (Exception)
        { }
        return false;
    }

    public async Task<string> GetUrlFile(string key)
    {
        var request = new GetPreSignedUrlRequest
        {
            BucketName = AppSettings.s3Bucket,
            Key = key,
            Expires = DateTime.Now.AddYears(10),
            Verb = HttpVerb.GET
        };
        string url = await _s3Client.GetPreSignedURLAsync(request);
        return url.Split('?')[0]; ;
    }

}