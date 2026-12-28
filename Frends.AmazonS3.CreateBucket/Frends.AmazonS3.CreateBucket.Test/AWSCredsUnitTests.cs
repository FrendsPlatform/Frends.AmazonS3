using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;
using Frends.AmazonS3.CreateBucket.Definitions;
using Frends.AmazonS3.CreateBucket.Enums;
using Frends.AmazonS3.CreateBucket.Tests.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;

namespace Frends.AmazonS3.CreateBucket.Tests;

[TestClass]
public class AWSCredsUnitTests
{
    public TestContext? TestContext { get; set; }
    private readonly string? _accessKey = Environment.GetEnvironmentVariable("HiQ_AWSS3Test_AccessKey");
    private readonly string? _secretAccessKey = Environment.GetEnvironmentVariable("HiQ_AWSS3Test_SecretAccessKey");
    private Connection _connection = new();
    private Options _options = new();
    private Input _input = new();
    private string? _bucketName;

    [TestInitialize]
    public void Init()
    {
        _connection = new Connection
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = _accessKey,
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        _options = new Options
        {
            ObjectLockEnabled = false,
            ThrowErrorOnFailure = true,
        };

        _bucketName = $"bucket-test-{Guid.NewGuid().ToString("N").Substring(0, 8)}".ToLower();
    }

    [TestCleanup]
    public async Task CleanUp()
    {
        try
        {
            using IAmazonS3 s3Client = new AmazonS3Client(_accessKey, _secretAccessKey, RegionEndpoint.EUCentral1);
            if (await AmazonS3Util.DoesS3BucketExistV2Async(s3Client, _bucketName))
            {
                var request = new DeleteBucketRequest
                {
                    BucketName = _bucketName
                };

                await s3Client.DeleteBucketAsync(request);
            }
        }
        catch (AmazonS3Exception ex)
        {
            throw new AmazonS3Exception(ex.Message);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    [TestMethod]
    public async Task CreateBucket_SuccessTest()
    {
        var acl = Acls.Private;
        _input.BucketName = _bucketName;
        _connection.Acl = acl;

        var result = await AmazonS3.CreateBucket(_input, _connection, _options, default);
        Assert.IsTrue(result.Success);
        Assert.AreEqual("eu-central-1", result.BucketLocation);
    }

    [TestMethod]
    public async Task CreateBucket_BucketAlreadyExistsTest()
    {
        var acl = Acls.Private;
        _input.BucketName = _bucketName;
        _connection.Acl = acl;

        var result = await AmazonS3.CreateBucket(_input, _connection, _options, default);
        Assert.IsTrue(result.Success);
        Assert.AreEqual("eu-central-1", result.BucketLocation);

        var result2 = await AmazonS3.CreateBucket(_input, _connection, _options, default);
        Assert.IsTrue(result2.Success);
        Assert.AreEqual("Bucket already exists.", result2.BucketLocation);
    }

    [TestMethod]
    public async Task CreateBucket_ExceptionHandlingTestThrow()
    {
        var acl = Acls.PublicRead;
        _input.BucketName = _bucketName;
        _connection.Acl = acl;

        var ex = await Assert.ThrowsExceptionAsync<Exception>(() => AmazonS3.CreateBucket(_input, _connection, _options, default));
        Assert.IsNotNull(ex.InnerException);
        Assert.IsTrue(ex.InnerException.Message.Contains("ACL", StringComparison.OrdinalIgnoreCase));
    }


    [TestMethod]
    public async Task CreateBucket_ExceptionHandlingTestResultFalse()
    {
        var acl = Acls.PublicRead;
        _input.BucketName = _bucketName;
        _connection.Acl = acl;
        _options.ThrowErrorOnFailure = false;

        var result = await AmazonS3.CreateBucket(_input, _connection, _options, default);
        Assert.IsFalse(result.Success);
        Assert.IsTrue(result.Error.Message.Contains("ACL", StringComparison.OrdinalIgnoreCase));
    }

    [TestMethod]
    public async Task CreateBucket_AccessKeyAuthentication()
    {
        _input.BucketName = _bucketName;

        var result = await AmazonS3.CreateBucket(_input, _connection, _options, default);

        Assert.IsTrue(result.Success);
        Assert.AreEqual("eu-central-1", result.BucketLocation);
    }

    [TestMethod]
    public async Task CreateBucket_DefaultCredentialChainAuthentication()
    {
        _input.BucketName = _bucketName;
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.DefaultCredentialChain,
            Region = Region.EuCentral1,
        };

        var result = await AmazonS3.CreateBucket(_input, connection, _options, default);

        Assert.IsTrue(result.Success);
        Assert.AreEqual("eu-central-1", result.BucketLocation);
    }

    [TestMethod]
    public async Task CreateBucket_AwsProfileAuthentication()
    {
        using var profile = new TemporaryAwsProfile(_accessKey!, _secretAccessKey!);
        _input.BucketName = _bucketName;
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuCentral1,
            ProfileName = profile.ProfileName,
            ProfilesLocation = profile.ProfilesLocation,
        };

        var result = await AmazonS3.CreateBucket(_input, connection, _options, default);

        Assert.IsTrue(result.Success);
        Assert.AreEqual("eu-central-1", result.BucketLocation);
    }

    [TestMethod]
    public async Task CreateBucket_AwsProfileDoesNotExist()
    {
        _input.BucketName = _bucketName;
        _options.ThrowErrorOnFailure = false;
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuCentral1,
            ProfileName = "profile-that-does-not-exist",
        };

        var result = await AmazonS3.CreateBucket(_input, connection, _options, default);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "profile-that-does-not-exist");
    }

    [TestMethod]
    public async Task CreateBucket_InvalidCredentials()
    {
        _input.BucketName = _bucketName;
        _options.ThrowErrorOnFailure = false;
        _connection.AccessKeyId = "AKIAINVALIDKEY000000";
        _connection.SecretAccessKey = "invalidsecretkeyinvalidsecretkeyinvalid00";

        var result = await AmazonS3.CreateBucket(_input, _connection, _options, default);

        Assert.IsFalse(result.Success);
        Assert.IsFalse(string.IsNullOrEmpty(result.Error.Message));
    }
}
