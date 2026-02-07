using Amazon.S3;
using Amazon.S3.Transfer;

namespace Dws.Vision.Services;

public class S3StorageService
{
    private readonly IConfiguration _config;
    private readonly ILogger<S3StorageService> _logger;
    private readonly IAmazonS3 _s3Client;

    public S3StorageService(IConfiguration config, ILogger<S3StorageService> logger)
    {
        _config = config;
        _logger = logger;

        var options = new AmazonS3Config
        {
            ServiceURL = _config.GetValue<string>("S3:ServiceUrl") ?? "http://localhost:9000",
            ForcePathStyle = true // Required for MinIO
        };

        var accessKey = _config.GetValue<string>("S3:AccessKey") ?? "minio";
        var secretKey = _config.GetValue<string>("S3:SecretKey") ?? "minio123";

        _s3Client = new AmazonS3Client(accessKey, secretKey, options);
    }

    private async Task EnsureBucketExistsAsync(string bucketName)
    {
        try
        {
            var bucketExists = await Amazon.S3.Util.AmazonS3Util.DoesS3BucketExistV2Async(_s3Client, bucketName);
            if (!bucketExists)
            {
                _logger.LogInformation("Creating bucket {Bucket}", bucketName);
                await _s3Client.PutBucketAsync(bucketName);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ensuring bucket {Bucket} exists", bucketName);
        }
    }

    public async Task<string> UploadImageAsync(string scanId, byte[] imageData, string angle = "top")
    {
        var bucketName = _config.GetValue<string>("S3:BucketName") ?? "dws-images";
        await EnsureBucketExistsAsync(bucketName);
        var fileName = $"{DateTime.UtcNow:yyyy/MM/dd}/{scanId}_{angle}.jpg";

        _logger.LogInformation("Uploading image {FileName} to bucket {Bucket}", fileName, bucketName);

        using var ms = new MemoryStream(imageData);
        var uploadRequest = new TransferUtilityUploadRequest
        {
            InputStream = ms,
            Key = fileName,
            BucketName = bucketName,
            ContentType = "image/jpeg"
        };

        var fileTransferUtility = new TransferUtility(_s3Client);
        await fileTransferUtility.UploadAsync(uploadRequest);

        // Return a simulated URL (in production this would be the S3 URL)
        return $"{_config.GetValue<string>("S3:ServiceUrl")}/{bucketName}/{fileName}";
    }
}
