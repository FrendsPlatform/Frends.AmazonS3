using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Frends.AmazonS3.UploadObject.Definitions;
using Frends.AmazonS3.UploadObject.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Frends.AmazonS3.UploadObject.Tests;

[TestClass]
public class PreSignedUnitTests : AwsS3TestBase
{
    private readonly string dir = Path.Combine(Environment.CurrentDirectory);

    [TestInitialize]
    public void Initialize()
    {
        Directory.CreateDirectory(Path.Combine(dir, "AWS"));
        File.AppendAllText(Path.Combine(dir, "AWS", "deletethis_presign.txt"), "Resource file deleted. (Presign)");
    }

    [TestCleanup]
    public async Task CleanUp()
    {
        if (Directory.Exists(Path.Combine(dir, "AWS")))
            Directory.Delete(Path.Combine(dir, "AWS"), true);

        using var client = new AmazonS3Client(AccessKey, SecretAccessKey, RegionEndpoint.EUCentral1);
        await client.DeleteObjectAsync(new DeleteObjectRequest
        {
            BucketName = BucketName,
            Key = "Upload2023/PreSigned/UploadTest.txt",
        });
    }

    [TestMethod]
    public async Task PreSignedUnitTest_UploadObject()
    {
        var s3Key = Path.Combine("Upload2023", "PreSigned", "UploadTest.txt").Replace("\\", "/");
        var input = NewInput(Path.Combine(dir, "AWS"), null);
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.PreSignedUrl,
            PreSignedUrl = CreatePresignedUrl(s3Key).ToString(),
            GatherDebugLog = false,
        };
        var options = DefaultOptions();

        var result = await AmazonS3.UploadObject(input, connection, options, CancellationToken.None);
        Assert.AreEqual(1, result.Objects.Count);
        Assert.IsTrue(result.Success);
        Assert.IsNull(result.DebugLog);
        Assert.IsTrue(result.Objects.Any(x => x.Contains("deletethis_presign.txt")));
    }

    [TestMethod]
    public async Task PreSignedUnitTest_MissingURL_ThrowErrorOnFailure_false()
    {
        var input = NewInput(Path.Combine(dir, "AWS"), null);
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.PreSignedUrl,
            PreSignedUrl = " ",
        };

        var result = await AmazonS3.UploadObject(input, connection, DefaultOptions(), CancellationToken.None);
        Assert.AreEqual(0, result.Objects.Count);
        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "PreSignedUrl");
    }

    [TestMethod]
    public async Task PreSignedUnitTest_MissingURL_ThrowErrorOnFailure_true()
    {
        var input = NewInput(Path.Combine(dir, "AWS"), null);
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.PreSignedUrl,
            PreSignedUrl = " ",
        };
        var options = DefaultOptions();
        options.ThrowErrorOnFailure = true;

        var ex = await Assert.ThrowsExceptionAsync<ValidationException>(async () =>
            await AmazonS3.UploadObject(input, connection, options, CancellationToken.None));
        Assert.IsTrue(ex.Message.Contains("PreSignedUrl"));
    }

    private static Uri CreatePresignedUrl(string key)
    {
        using var client = new AmazonS3Client(AccessKey, SecretAccessKey, RegionEndpoint.EUCentral1);
        GetPreSignedUrlRequest request = new()
        {
            BucketName = BucketName,
            Key = key,
            Verb = HttpVerb.PUT,
            Expires = DateTime.UtcNow.AddMinutes(15),
        };
        return new Uri(client.GetPreSignedURL(request));
    }
}
