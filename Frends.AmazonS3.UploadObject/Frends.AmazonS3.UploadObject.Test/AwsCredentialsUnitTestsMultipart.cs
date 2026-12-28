using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Frends.AmazonS3.UploadObject.Definitions;
using Frends.AmazonS3.UploadObject.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Frends.AmazonS3.UploadObject.Tests;

[TestClass]
public class AwsCredentialsUnitTestsMultipart : AwsS3TestBase
{
    private readonly string dir = Path.Combine(Environment.CurrentDirectory);
    private Connection connection = new();
    private Input input = new();
    private Options options = new();

    [TestInitialize]
    public void Initialize()
    {
        input = NewInput(Path.Combine(dir, "AWS"));
        connection = DefaultConnection();
        connection.UseMultipartUpload = true;
        connection.PartSize = 100;
        options = DefaultOptions();

        Directory.CreateDirectory(Path.Combine(dir, "AWS"));

        var fileList = new List<string>
        {
            Path.Combine(dir, "AWS", "test1.txt"),
            Path.Combine(dir, "AWS", "test2")
        };
        long targetSizeInBytes = 6L * 1024L * 1024L; // 6 MB in bytes

        foreach (var file in fileList)
            if (!File.Exists(file))
                CreateDummyFile(file, targetSizeInBytes);
    }

    [TestCleanup]
    public async Task CleanUp()
    {
        var awsDirectory = Path.Combine(dir, "AWS");
        if (Directory.Exists(awsDirectory))
            Directory.Delete(awsDirectory, true);

        using var client = new AmazonS3Client(AccessKey, SecretAccessKey, RegionEndpoint.EUCentral1);
        var response = await client.ListObjectsAsync(new ListObjectsRequest { BucketName = BucketName });
        var objects = response.S3Objects;

        if (objects == null) return;

        foreach (var obj in objects)
        {
            await client.DeleteObjectAsync(new DeleteObjectRequest
            {
                BucketName = obj.BucketName,
                Key = obj.Key,
            });
        }
    }

    [TestMethod]
    public async Task AwsCredentials_Upload()
    {
        var result = await AmazonS3.UploadObject(input, connection, options, CancellationToken.None);
        Assert.AreEqual(2, result.Objects.Count);
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.DebugLog);
        Assert.IsTrue(result.Objects.Any(x => x.Contains("test1.txt")));
    }

    [TestMethod]
    public async Task AwsCredentials_Missing_FailOnErrorResponse_False()
    {
        connection.AccessKeyId = null;
        connection.SecretAccessKey = "";

        var result = await AmazonS3.UploadObject(input, connection, options, CancellationToken.None);
        Assert.AreEqual(0, result.Objects.Count);
        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "AccessKeyId");
    }

    [TestMethod]
    public async Task AwsCredentials_Missing_ThrowErrorOnFailure_True()
    {
        connection.AccessKeyId = null;
        connection.SecretAccessKey = "";
        options.ThrowErrorOnFailure = true;

        var ex = await Assert.ThrowsExceptionAsync<ValidationException>(async () =>
            await AmazonS3.UploadObject(input, connection, options, CancellationToken.None));
        Assert.IsTrue(ex.Message.Contains("AccessKeyId"));
    }

    private static void CreateDummyFile(string filePath, long targetSizeInBytes)
    {
        const int bufferSize = 1024 * 1024; // 1 MB buffer size
        byte[] buffer = new byte[bufferSize];
        var random = new Random();

        using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        long bytesWritten = 0;

        while (bytesWritten < targetSizeInBytes)
        {
            random.NextBytes(buffer);
            int bytesToWrite = (int)Math.Min(buffer.Length, targetSizeInBytes - bytesWritten);
            fileStream.Write(buffer, 0, bytesToWrite);
            bytesWritten += bytesToWrite;
        }
    }
}
