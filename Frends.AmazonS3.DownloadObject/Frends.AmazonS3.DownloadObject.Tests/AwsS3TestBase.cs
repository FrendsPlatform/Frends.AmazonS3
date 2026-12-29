using System;

namespace Frends.AmazonS3.DownloadObject.Tests;

public abstract class AwsS3TestBase
{
    static AwsS3TestBase()
    {
        DotNetEnv.Env.TraversePath().Load("./.env.local");

        AccessKey = Environment.GetEnvironmentVariable("HIQ_AWSS3TEST_ACCESSKEY");
        SecretAccessKey = Environment.GetEnvironmentVariable("HIQ_AWSS3TEST_SECRETACCESSKEY");
        BucketName = Environment.GetEnvironmentVariable("HIQ_AWSS3TEST_BUCKETNAME");

        Environment.SetEnvironmentVariable("AWS_ACCESS_KEY_ID", AccessKey);
        Environment.SetEnvironmentVariable("AWS_SECRET_ACCESS_KEY", SecretAccessKey);
    }

    protected static string AccessKey { get; }

    protected static string SecretAccessKey { get; }

    protected static string BucketName { get; }
}
