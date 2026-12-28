using System;
using dotenv.net;

namespace Frends.AmazonS3.CreateBucket.Tests;

public abstract class AwsS3TestBase
{
    protected static string? AccessKey { get; }

    protected static string? SecretAccessKey { get; }

    static AwsS3TestBase()
    {
        DotEnv.Load();

        AccessKey = Environment.GetEnvironmentVariable("HIQ_AWSS3TEST_ACCESSKEY");
        SecretAccessKey = Environment.GetEnvironmentVariable("HIQ_AWSS3TEST_SECRETACCESSKEY");

        Environment.SetEnvironmentVariable("AWS_ACCESS_KEY_ID", AccessKey);
        Environment.SetEnvironmentVariable("AWS_SECRET_ACCESS_KEY", SecretAccessKey);
    }
}
