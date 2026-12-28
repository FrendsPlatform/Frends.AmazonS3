using dotenv.net;
using System;

namespace Frends.AmazonS3.CreateBucket.Tests;

public abstract class AwsS3TestBase
{
    protected static string? AccessKey { get; }

    protected static string? SecretAccessKey { get; }

    static AwsS3TestBase()
    {
        DotEnv.Load();

        // Standard AWS names, so the default credential chain can also read them.
        AccessKey = Environment.GetEnvironmentVariable("AWS_ACCESS_KEY_ID");
        SecretAccessKey = Environment.GetEnvironmentVariable("AWS_SECRET_ACCESS_KEY");
    }
}
