using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;
using Frends.AmazonS3.ListObjects.Definitions;
using Frends.AmazonS3.ListObjects.Enums;
using Frends.AmazonS3.ListObjects.Tests.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Frends.AmazonS3.ListObjects.Tests;

/// <summary>
/// Test cases for Amazon ListObjects task.
/// </summary>
[TestClass]
public class ListObjectsTest : AwsS3TestBase
{
    private readonly string? _accessKey = AccessKey;
    private readonly string? _secretAccessKey = SecretAccessKey;
    private readonly List<string> _testFiles =
    [
        "testfile1.txt",
        "testfolder/testfile2.txt",
        "2020/11/23/file3.txt",
        "testfolder/subfolder/20220401.txt",
    ];

    private string _bucketName = string.Empty;
    private IAmazonS3? _s3Client;
    private Connection _connection = new();
    private Input _input = new();
    private Options _options = new();

    [TestInitialize]
    public async Task Init()
    {
        // Unique name, so parallel runs (e.g. net8.0 and net10.0) do not share the bucket.
        _bucketName = $"frends-listobjects-test-{Guid.NewGuid():N}";
        _s3Client = new AmazonS3Client(_accessKey, _secretAccessKey, RegionEndpoint.EUCentral1);

        await _s3Client.PutBucketAsync(_bucketName);

        foreach (var file in _testFiles)
        {
            await _s3Client.PutObjectAsync(new PutObjectRequest
            {
                BucketName = _bucketName,
                Key = file,
                ContentBody = "test content",
            });
        }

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
            ErrorMessageOnFailure = string.Empty,
        };
    }

    [TestCleanup]
    public async Task Cleanup()
    {
        try
        {
            if (_s3Client != null && await AmazonS3Util.DoesS3BucketExistV2Async(_s3Client, _bucketName))
            {
                var listResponse = await _s3Client.ListObjectsV2Async(new ListObjectsV2Request { BucketName = _bucketName });

                if (listResponse.S3Objects is { Count: > 0 })
                {
                    await _s3Client.DeleteObjectsAsync(new DeleteObjectsRequest
                    {
                        BucketName = _bucketName,
                        Objects = [.. listResponse.S3Objects.Select(x => new KeyVersion { Key = x.Key })],
                    });
                }

                await _s3Client.DeleteBucketAsync(_bucketName);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cleanup failed: {ex.Message}");
        }
        finally
        {
            _s3Client?.Dispose();
        }
    }

    [TestMethod]
    public async Task ListAllTest()
    {
        var result = await AmazonS3.ListObjects(_input, _connection, _options, default);

        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.IsNull(result.Error);
        CollectionAssert.AreEquivalent(_testFiles, result.Objects.Select(x => x.Key).ToList());
    }

    [TestMethod]
    public async Task UsingStartAfterTest()
    {
        _options.StartAfter = "testfolder/subfolder/20220401.txt";

        var result = await AmazonS3.ListObjects(_input, _connection, _options, default);

        Assert.IsTrue(result.Success, result.Error?.Message);
        CollectionAssert.AreEquivalent(new List<string> { "testfolder/testfile2.txt" }, result.Objects.Select(x => x.Key).ToList());
    }

    [TestMethod]
    public async Task UsingPrefixTest()
    {
        _options.Prefix = "2020/11/23/";
        _options.MaxKeys = 100;

        var result = await AmazonS3.ListObjects(_input, _connection, _options, default);

        Assert.IsTrue(result.Success, result.Error?.Message);
        CollectionAssert.AreEquivalent(new List<string> { "2020/11/23/file3.txt" }, result.Objects.Select(x => x.Key).ToList());
    }

    [TestMethod]
    public async Task PaginationTest()
    {
        _options.MaxKeys = 1;

        var result = await AmazonS3.ListObjects(_input, _connection, _options, default);

        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(_testFiles.Count, result.Objects.Count);
    }

    #region Authentication

    [TestMethod]
    public async Task AccessKeyAuthenticationTest()
    {
        var result = await AmazonS3.ListObjects(_input, _connection, _options, default);

        Assert.IsTrue(result.Success, result.Error?.Message);
    }

    [TestMethod]
    public async Task DefaultCredentialChainAuthenticationTest()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.DefaultCredentialChain,
            Region = Region.EuCentral1,
        };

        var result = await AmazonS3.ListObjects(_input, connection, _options, default);

        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(_testFiles.Count, result.Objects.Count);
    }

    [TestMethod]
    public async Task AwsProfileAuthenticationTest()
    {
        using var profile = new TemporaryAwsProfile(_accessKey!, _secretAccessKey!);
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuCentral1,
            ProfileName = profile.ProfileName,
            ProfilesLocation = profile.ProfilesLocation,
        };

        var result = await AmazonS3.ListObjects(_input, connection, _options, default);

        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(_testFiles.Count, result.Objects.Count);
    }

    [TestMethod]
    public async Task AwsProfileDoesNotExistTest()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuCentral1,
            ProfileName = "profile-that-does-not-exist",
        };

        var result = await AmazonS3.ListObjects(_input, connection, _options, default);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "profile-that-does-not-exist");
    }

    [TestMethod]
    public async Task MissingKeyNoThrowTest()
    {
        _connection.AccessKeyId = null;

        var result = await AmazonS3.ListObjects(_input, _connection, _options, default);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.ErrorMessage, "AccessKeyId");
        Assert.AreEqual(0, result.Objects.Count);
        Assert.IsNotNull(result.Error);
        Assert.IsInstanceOfType(result.Error.AdditionalInfo, typeof(ValidationException));
    }

    [TestMethod]
    public async Task MissingBucketNameTest()
    {
        _input.BucketName = string.Empty;

        var result = await AmazonS3.ListObjects(_input, _connection, _options, default);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "BucketName");
    }

    [TestMethod]
    public async Task NullConnectionTest()
    {
        _options.ThrowErrorOnFailure = true;

        await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            AmazonS3.ListObjects(_input, null!, _options, default));
    }

    [TestMethod]
    public async Task NullInputTest()
    {
        _options.ThrowErrorOnFailure = true;

        await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            AmazonS3.ListObjects(null!, _connection, _options, default));
    }

    #endregion

    #region Class tests

    [TestMethod]
    public void ConnectionClassTest()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = "test-access-key",
            SecretAccessKey = "test-secret-key",
            Region = Region.EuWest1,
        };

        Assert.AreEqual(AuthenticationType.AccessKey, connection.AuthenticationType);
        Assert.AreEqual("test-access-key", connection.AccessKeyId);
        Assert.AreEqual("test-secret-key", connection.SecretAccessKey);
        Assert.AreEqual(Region.EuWest1, connection.Region);
    }

    [TestMethod]
    public void OptionsClassDefaultValuesTest()
    {
        var options = new Options();

        Assert.AreEqual(1000, options.MaxKeys);
        Assert.IsTrue(options.ThrowErrorOnFailure);
        Assert.IsNull(options.Prefix);
        Assert.IsNull(options.Delimiter);
        Assert.IsNull(options.StartAfter);
        Assert.IsNull(options.ErrorMessageOnFailure);
    }

    [TestMethod]
    public void OptionsClassPropertyAssignmentTest()
    {
        var options = new Options
        {
            Prefix = "test-prefix/",
            Delimiter = "/",
            MaxKeys = 500,
            StartAfter = "test-start-after",
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = "Custom error message",
        };

        Assert.AreEqual("test-prefix/", options.Prefix);
        Assert.AreEqual("/", options.Delimiter);
        Assert.AreEqual(500, options.MaxKeys);
        Assert.AreEqual("test-start-after", options.StartAfter);
        Assert.IsFalse(options.ThrowErrorOnFailure);
        Assert.AreEqual("Custom error message", options.ErrorMessageOnFailure);
    }

    [TestMethod]
    public void ErrorClassMessageOnlyTest()
    {
        var error = new Error("Test error message");

        Assert.AreEqual("Test error message", error.Message);
        Assert.IsNull(error.AdditionalInfo);
    }

    [TestMethod]
    public void ErrorClassWithAdditionalInfoTest()
    {
        var additionalInfo = new { Code = 500, Details = "Internal server error" };
        var error = new Error("Test error message", additionalInfo);

        Assert.AreEqual("Test error message", error.Message);
        Assert.AreEqual(500, error.AdditionalInfo.Code);
        Assert.AreEqual("Internal server error", error.AdditionalInfo.Details);
    }

    [TestMethod]
    public void ResultClassSuccessTest()
    {
        var bucketObjects = new List<BucketObject>
        {
            new()
            {
                BucketName = "test-bucket",
                Key = "test-key",
                Size = 1024,
                Etag = "test-etag",
                LastModified = DateTime.Now,
            },
        };

        var result = new Result(bucketObjects);

        Assert.IsTrue(result.Success);
        Assert.AreEqual(1, result.Objects.Count);
        Assert.IsNull(result.Error);
        Assert.AreEqual(string.Empty, result.ErrorMessage);
    }

    [TestMethod]
    public void ResultClassErrorStringTest()
    {
        var result = new Result("Test error message");

        Assert.IsFalse(result.Success);
        Assert.AreEqual(0, result.Objects.Count);
        Assert.AreEqual("Test error message", result.Error.Message);
        Assert.AreEqual("Test error message", result.ErrorMessage);
    }

    [TestMethod]
    public void ResultClassErrorObjectTest()
    {
        var error = new Error("Test error message", new { Code = 404 });
        var result = new Result(error);

        Assert.IsFalse(result.Success);
        Assert.AreEqual(0, result.Objects.Count);
        Assert.AreEqual("Test error message", result.Error.Message);
        Assert.AreEqual("Test error message", result.ErrorMessage);
        Assert.AreEqual(404, result.Error.AdditionalInfo.Code);
    }

    [TestMethod]
    public void InputClassTest()
    {
        var input = new Input { BucketName = "test-bucket-name" };

        Assert.AreEqual("test-bucket-name", input.BucketName);
    }

    #endregion

    private static Connection InvalidCredentialsConnection() => new()
    {
        AuthenticationType = AuthenticationType.AccessKey,
        AccessKeyId = "AKIAINVALIDKEY000000",
        SecretAccessKey = "invalidsecretkeyinvalidsecretkeyinvalid00",
        Region = Region.EuCentral1,
    };
}
