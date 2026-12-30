using System;
using dotenv.net;
using Frends.AmazonS3.UploadObject.Definitions;
using Frends.AmazonS3.UploadObject.Enums;

namespace Frends.AmazonS3.UploadObject.Tests;

public abstract class AwsS3TestBase
{
    protected const string BucketPrefix = "frends-upload-object-tests-";

    protected static string BucketName { get; } = $"{BucketPrefix}{Guid.NewGuid():N}";

    protected static string? AccessKey { get; }

    protected static string? SecretAccessKey { get; }

    static AwsS3TestBase()
    {
        DotEnv.Load();

        AccessKey = Environment.GetEnvironmentVariable("ACCESS_KEY");
        SecretAccessKey = Environment.GetEnvironmentVariable("SECRET_ACCESS_KEY");

        Environment.SetEnvironmentVariable("AWS_ACCESS_KEY_ID", AccessKey);
        Environment.SetEnvironmentVariable("AWS_SECRET_ACCESS_KEY", SecretAccessKey);


    }

    protected static Connection DefaultConnection() => new()
    {
        AuthenticationType = AuthenticationType.AccessKey,
        Region = Region.EuCentral1,
        AccessKeyId = AccessKey,
        SecretAccessKey = SecretAccessKey,
        GatherDebugLog = true,
        UseMultipartUpload = false,
    };

    protected static Options DefaultOptions() => new()
    {
        ThrowErrorIfNoMatch = false,
        ThrowErrorOnFailure = false,
        ErrorMessageOnFailure = string.Empty,
    };

    protected static Input NewInput(string sourceDirectory, string? targetDirectory = "Upload2023/") => new()
    {
        SourceDirectory = sourceDirectory,
        FileMask = null,
        TargetDirectory = targetDirectory,
        BucketName = BucketName,
        UploadFromCurrentDirectoryOnly = false,
        PreserveFolderStructure = false,
        DeleteSource = false,
    };
}
