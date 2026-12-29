using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;
using Frends.AmazonS3.DeleteBucket.Definitions;
using Frends.AmazonS3.DeleteBucket.Enums;
using Frends.AmazonS3.DeleteBucket.Tests.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Frends.AmazonS3.DeleteBucket.Tests;

[TestClass]
public class AWSCredsUnitTests : AwsS3TestBase
{
    private readonly string? _accessKey = AccessKey;
    private readonly string? _secretAccessKey = SecretAccessKey;
    private Connection _connection = new();
    private Input _input = new();
    private Options _options = new();
    private string _bucketName = string.Empty;

    [TestInitialize]
    public async Task Init()
    {
        // Unique name, so parallel runs (e.g. net8.0 and net10.0) do not share the bucket.
        _bucketName = $"frends-delete-bucket-test-{Guid.NewGuid():N}";

        _connection = new Connection
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = _accessKey,
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        _input = new Input
        {
            BucketName = _bucketName,
        };

        _options = new Options
        {
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = ""
        };

        using IAmazonS3 s3Client = new AmazonS3Client(_accessKey, _secretAccessKey, RegionEndpoint.EUCentral1);
        if (!await AmazonS3Util.DoesS3BucketExistV2Async(s3Client, _bucketName))
            await s3Client.PutBucketAsync(_bucketName);
    }

    [TestCleanup]
    public async Task CleanUp()
    {
        using IAmazonS3 s3Client = new AmazonS3Client(_accessKey, _secretAccessKey, RegionEndpoint.EUCentral1);
        if (await AmazonS3Util.DoesS3BucketExistV2Async(s3Client, _bucketName))
            await s3Client.DeleteBucketAsync(new DeleteBucketRequest { BucketName = _bucketName });
    }

    [TestMethod]
    public async Task DeleteBucket_SuccessTest()
    {
        var result = await AmazonS3.DeleteBucket(_input, _connection, _options, default);
        Assert.IsTrue(result.Success);
        Assert.IsNull(result.Error);
    }

    [TestMethod]
    public async Task DeleteBucket_BucketDoesNotExistTest()
    {
        var result = await AmazonS3.DeleteBucket(_input, _connection, _options, default);
        Assert.IsTrue(result.Success);
        Assert.IsNull(result.Error);

        var result2 = await AmazonS3.DeleteBucket(_input, _connection, _options, default);
        Assert.IsTrue(result2.Success);
        Assert.IsNull(result2.Error);
    }

    [TestMethod]
    public async Task DeleteBucket_ExceptionHandlingTest()
    {
        var connection = InvalidCredentialsConnection();
        var options = new Options { ThrowErrorOnFailure = true };

        var ex = await Assert.ThrowsExceptionAsync<AmazonS3Exception>(() =>
            AmazonS3.DeleteBucket(_input, connection, options, default));
        Assert.IsFalse(string.IsNullOrEmpty(ex.Message));
    }

    [TestMethod]
    public async Task DeleteBucket_ThrowErrorOnFailureFalseTest()
    {
        var connection = InvalidCredentialsConnection();
        var options = new Options { ThrowErrorOnFailure = false };

        var result = await AmazonS3.DeleteBucket(_input, connection, options, default);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsNotNull(result.Error.Message);
        Assert.IsInstanceOfType(result.Error.AdditionalInfo, typeof(AmazonS3Exception));
    }

    [TestMethod]
    public async Task DeleteBucket_CustomErrorMessageTest()
    {
        var connection = InvalidCredentialsConnection();
        var customErrorMessage = "Custom error message for bucket deletion failure";
        var options = new Options
        {
            ThrowErrorOnFailure = true,
            ErrorMessageOnFailure = customErrorMessage
        };

        var ex = await Assert.ThrowsExceptionAsync<Exception>(() =>
            AmazonS3.DeleteBucket(_input, connection, options, default));
        Assert.AreEqual(customErrorMessage, ex.Message);
        Assert.IsNotNull(ex.InnerException);
    }

    [TestMethod]
    public async Task DeleteBucket_CustomErrorMessageWithThrowFalseTest()
    {
        var connection = InvalidCredentialsConnection();
        var customErrorMessage = "Custom error message for bucket deletion failure";
        var options = new Options
        {
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = customErrorMessage
        };

        var result = await AmazonS3.DeleteBucket(_input, connection, options, default);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Message.StartsWith(customErrorMessage));
    }

    [TestMethod]
    public async Task DeleteBucket_EmptyBucketNameTest()
    {
        var input = new Input
        {
            BucketName = "",
        };

        var result = await AmazonS3.DeleteBucket(input, _connection, _options, default);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsNotNull(result.Error.Message);
    }

    [TestMethod]
    public async Task DeleteBucket_NullBucketNameTest()
    {
        var input = new Input
        {
            BucketName = null,
        };

        var result = await AmazonS3.DeleteBucket(input, _connection, _options, default);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsNotNull(result.Error.Message);
    }

    [TestMethod]
    public async Task DeleteBucket_InvalidBucketNameTest()
    {
        var input = new Input
        {
            BucketName = "Invalid_Bucket_Name_With_Underscores_And_Capitals",
        };

        var result = await AmazonS3.DeleteBucket(input, _connection, _options, default);
        Assert.IsTrue(result.Success);
        Assert.IsNull(result.Error);
    }

    [TestMethod]
    public async Task DeleteBucket_InvalidRegionTest()
    {
        _connection.Region = (Region)999;

        var result = await AmazonS3.DeleteBucket(_input, _connection, _options, default);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
    }

    [TestMethod]
    public async Task DeleteBucket_NullConnectionTest()
    {
        var options = new Options { ThrowErrorOnFailure = true };

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            AmazonS3.DeleteBucket(_input, null, options, default));
    }

    [TestMethod]
    public async Task DeleteBucket_NullInputTest()
    {
        var options = new Options { ThrowErrorOnFailure = true };

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            AmazonS3.DeleteBucket(null, _connection, options, default));
    }

    [TestMethod]
    public async Task DeleteBucket_AccessKeyAuthentication()
    {
        var result = await AmazonS3.DeleteBucket(_input, _connection, _options, default);

        Assert.IsTrue(result.Success);
    }

    [TestMethod]
    public async Task DeleteBucket_DefaultCredentialChainAuthentication()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.DefaultCredentialChain,
            Region = Region.EuCentral1,
        };

        var result = await AmazonS3.DeleteBucket(_input, connection, _options, default);

        Assert.IsTrue(result.Success, result.Error?.Message);
    }

    [TestMethod]
    public async Task DeleteBucket_AwsProfileAuthentication()
    {
        using var profile = new TemporaryAwsProfile(_accessKey!, _secretAccessKey!);
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuCentral1,
            ProfileName = profile.ProfileName,
            ProfilesLocation = profile.ProfilesLocation,
        };

        var result = await AmazonS3.DeleteBucket(_input, connection, _options, default);

        Assert.IsTrue(result.Success, result.Error?.Message);
    }

    [TestMethod]
    public async Task DeleteBucket_AwsProfileDoesNotExist()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuCentral1,
            ProfileName = "profile-that-does-not-exist",
        };

        var result = await AmazonS3.DeleteBucket(_input, connection, _options, default);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "profile-that-does-not-exist");
    }

    [TestMethod]
    public async Task DeleteBucket_InvalidCredentials()
    {
        var connection = InvalidCredentialsConnection();

        var result = await AmazonS3.DeleteBucket(_input, connection, _options, default);

        Assert.IsFalse(result.Success);
        Assert.IsFalse(string.IsNullOrEmpty(result.Error.Message));
    }

    private static Connection InvalidCredentialsConnection() => new()
    {
        AuthenticationType = AuthenticationType.AccessKey,
        AccessKeyId = "AKIAINVALIDKEY000000",
        SecretAccessKey = "invalidsecretkeyinvalidsecretkeyinvalid00",
        Region = Region.EuCentral1,
    };
}
