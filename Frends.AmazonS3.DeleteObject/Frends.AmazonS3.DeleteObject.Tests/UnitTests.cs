using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Amazon.S3;
using Amazon;
using Amazon.S3.Model;
using Frends.AmazonS3.DeleteObject.Definitions;
using Frends.AmazonS3.DeleteObject.Enums;
using Frends.AmazonS3.DeleteObject.Helpers;
using Frends.AmazonS3.DeleteObject.Tests.Helpers;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
namespace Frends.AmazonS3.DeleteObject.Tests;

[TestClass]
public class UnitTests : AwsS3TestBase
{
    private readonly string? _accessKey = AccessKey;
    private readonly string? _secretAccessKey = SecretAccessKey;
    private readonly string? _bucketName = BucketName;
    private readonly string _dir = Path.Combine(Environment.CurrentDirectory);
    private readonly string _tempDir = Path.Combine(Environment.CurrentDirectory, "TempFiles");

    // Unique per test, so parallel runs (e.g. net8.0 and net10.0) do not touch each other's objects.
    private string _runId = string.Empty;

    [TestInitialize]
    public async Task Init()
    {
        _runId = Guid.NewGuid().ToString("N");
        var key = "ExampleFile";
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = key, VersionId = null }, };

        if (!await FileExistsInS3(key))
            await CreateTestFiles(objects);
    }

    [TestCleanup]
    public async Task TestCleanup()
    {
        CleanUp();
        await DeleteTestObjects();
    }

    private void CleanUp()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, true);
    }

    private string Key(string name) => $"{_runId}-{name}";

    private async Task DeleteTestObjects()
    {
        using var client = new AmazonS3Client(_accessKey, _secretAccessKey, RegionEndpoint.EUCentral1);
        var response = await client.ListObjectsV2Async(new ListObjectsV2Request { BucketName = _bucketName, Prefix = _runId });
        foreach (var obj in response.S3Objects ?? new List<S3Object>())
            await client.DeleteObjectAsync(_bucketName, obj.Key);
    }

    [TestMethod]
    public async Task DeleteSingleObject_NoVersion()
    {
        var key = Key("Key1.txt");
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = key, VersionId = null } };
        var handlers = new List<NotExistsHandler>() { NotExistsHandler.None, NotExistsHandler.Info, NotExistsHandler.Throw };

        foreach (var handler in handlers)
        {
            await CreateTestFiles(objects);

            var input = new Input()
            {
                Objects = objects,
                ActionOnObjectNotFound = handler,
            };

            var connection = new Connection()
            {
                AuthenticationType = AuthenticationType.AccessKey,
                AccessKeyId = _accessKey,
                SecretAccessKey = _secretAccessKey,
                Region = Region.EuCentral1,
            };

            var options = new Options()
            {
                Timeout = 1,
                ThrowErrorOnFailure = false,
                ErrorMessageOnFailure = ""
            };

            var result = await AmazonS3.DeleteObject(input, connection, options, default);
            Assert.IsTrue(result.Success);
            Assert.AreEqual(objects.Length, result.DeletedObjects.Count);
            Assert.AreEqual(_bucketName, result.DeletedObjects[0].BucketName);
            Assert.AreEqual(key, result.DeletedObjects[0].Key);
            Assert.IsNotNull(result.DeletedObjects[0].VersionId);
            Assert.IsFalse(FileExistsInS3(key).Result);
            Assert.IsTrue(FileExistsInS3("ExampleFile").Result);

            CleanUp();
        }
    }

    [TestMethod]
    public async Task DeleteSingleObject_WrongRegions()
    {
        var key = Key("Key1.txt");
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = key, VersionId = null } };
        var regions = new List<Region>() { Region.AfSouth1, Region.ApEast1, Region.ApNortheast1, Region.ApNortheast2, Region.ApNortheast3, Region.ApSouth1, Region.ApSoutheast1, Region.ApSoutheast2, Region.CaCentral1, Region.CnNorth1, Region.CnNorthwest1, Region.EuNorth1, Region.EuSouth1, Region.EuWest1, Region.EuWest2, Region.EuWest3, Region.MeSouth1, Region.SaEast1, Region.UsEast1, Region.UsEast2, Region.UsWest1, Region.UsWest2 };

        foreach (var region in regions)
        {
            await CreateTestFiles(objects);

            var input = new Input()
            {
                Objects = objects,
                ActionOnObjectNotFound = NotExistsHandler.None,
            };

            var connection = new Connection()
            {
                AuthenticationType = AuthenticationType.AccessKey,
                AccessKeyId = _accessKey,
                SecretAccessKey = _secretAccessKey,
                Region = region,
            };

            var options = new Options()
            {
                Timeout = 0,
                ThrowErrorOnFailure = true,
                ErrorMessageOnFailure = ""
            };

            var ex = await Assert.ThrowsExceptionAsync<Exception>(async () => await AmazonS3.DeleteObject(input, connection, options, default));
            Assert.IsNotNull(ex);
        }

        CleanUp();
    }

    [TestMethod]
    public async Task DeleteMultipleObjects()
    {
        var keys = new[] { Key("Key1.txt"), Key("Key2.txt"), Key("Key3.txt") };
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = keys[0] }, new S3ObjectArray { BucketName = _bucketName, Key = keys[1] }, new S3ObjectArray { BucketName = _bucketName, Key = keys[2] } };
        var handlers = new List<NotExistsHandler>() { NotExistsHandler.None, NotExistsHandler.Info, NotExistsHandler.Throw };

        foreach (var handler in handlers)
        {
            await CreateTestFiles(objects);

            var input = new Input()
            {
                Objects = objects,
                ActionOnObjectNotFound = handler,
            };

            var connection = new Connection()
            {
                AuthenticationType = AuthenticationType.AccessKey,
                AccessKeyId = _accessKey,
                SecretAccessKey = _secretAccessKey,
                Region = Region.EuCentral1,
            };

            var options = new Options()
            {
                Timeout = 1,
                ThrowErrorOnFailure = false,
                ErrorMessageOnFailure = ""
            };

            var result = await AmazonS3.DeleteObject(input, connection, options, default);
            Assert.IsTrue(result.Success);
            Assert.AreEqual(objects.Length, result.DeletedObjects.Count);

            for (int i = 0; i < objects.Length; i++)
            {
                Assert.AreEqual(_bucketName, result.DeletedObjects[i].BucketName);
                Assert.AreEqual(keys[i], result.DeletedObjects[i].Key);
                Assert.IsNotNull(result.DeletedObjects[i].VersionId);
                Assert.IsFalse(FileExistsInS3(keys[i]).Result);
            }

            Assert.IsTrue(FileExistsInS3("ExampleFile").Result);

            CleanUp();
        }
    }

    [TestMethod]
    public async Task DeleteMultipleObjects_ReturnInfoOfNonExistingObject()
    {
        var keys = new[] { Key("Key1.txt"), Key("Key2.txt"), Key("Key3.txt") };
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = keys[0] }, new S3ObjectArray { BucketName = _bucketName, Key = keys[1] }, new S3ObjectArray { BucketName = _bucketName, Key = keys[2] } };

        await CreateTestFiles(objects);

        var inputSingle = new Input()
        {
            Objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = keys[0] } },
            ActionOnObjectNotFound = NotExistsHandler.Info,
        };

        var input = new Input()
        {
            Objects = objects,
            ActionOnObjectNotFound = NotExistsHandler.Info,
        };

        var connection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = _accessKey,
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        var options = new Options()
        {
            Timeout = 1,
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = ""
        };

        // Delete one of the keys.
        var deleteSingle = await AmazonS3.DeleteObject(inputSingle, connection, options, default);
        Assert.IsTrue(deleteSingle.Success);
        Assert.AreEqual(1, deleteSingle.DeletedObjects.Count);
        Assert.IsFalse(FileExistsInS3(keys[0]).Result);

        // Now the real test.
        var result = await AmazonS3.DeleteObject(input, connection, options, default);
        Assert.IsTrue(result.Success);
        Assert.AreEqual(objects.Length, result.DeletedObjects.Count);

        for (int i = 0; i < objects.Length; i++)
        {
            Assert.AreEqual(_bucketName, result.DeletedObjects[i].BucketName);
            Assert.AreEqual(keys[i], result.DeletedObjects[i].Key);
            if (result.DeletedObjects[i].Key == keys[0])
            {
                Assert.IsNull(result.DeletedObjects[i].VersionId);
            }
            else
            {
                Assert.IsNotNull(result.DeletedObjects[i].VersionId);
            }
            Assert.IsFalse(FileExistsInS3(keys[i]).Result);
        }

        Assert.IsTrue(FileExistsInS3("ExampleFile").Result);
    }

    [TestMethod]
    public async Task DeleteObject_NotExistsHandler_Throw()
    {
        var key = Key("Foo");
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = key, VersionId = null } };

        var input = new Input()
        {
            Objects = objects,
            ActionOnObjectNotFound = NotExistsHandler.Throw,
        };

        var connection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = _accessKey,
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        var options = new Options()
        {
            Timeout = 1,
            ThrowErrorOnFailure = true,
            ErrorMessageOnFailure = ""
        };

        var ex = await Assert.ThrowsExceptionAsync<Exception>(async () => await AmazonS3.DeleteObject(input, connection, options, default));
        Assert.IsTrue(ex.Message.Contains("doesn't exist"));
    }

    [TestMethod]
    public async Task DeleteSingleObject_MissingInputs()
    {
        var key = Key("Foo");
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = key, VersionId = null } };

        var input = new Input()
        {
            Objects = objects,
            ActionOnObjectNotFound = NotExistsHandler.None,
        };

        var connection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = "",
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        var options = new Options()
        {
            Timeout = 1,
            ThrowErrorOnFailure = true,
            ErrorMessageOnFailure = ""
        };

        var ex = await Assert.ThrowsExceptionAsync<Exception>(async () => await AmazonS3.DeleteObject(input, connection, options, default));
        Assert.IsInstanceOfType(ex.InnerException, typeof(ValidationException));
        StringAssert.Contains(ex.InnerException!.Message, "AccessKeyId is required");
    }

    [TestMethod]
    public async Task DeleteSingleObject_Missing_AwsSecretAccessKey()
    {
        var key = Key("Foo");
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = key, VersionId = null } };

        var input = new Input()
        {
            Objects = objects,
            ActionOnObjectNotFound = NotExistsHandler.None,
        };

        var connection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = _accessKey,
            SecretAccessKey = "",
            Region = Region.EuCentral1,
        };
        var options = new Options()
        {
            Timeout = 1,
            ThrowErrorOnFailure = true,
            ErrorMessageOnFailure = ""
        };

        var ex = await Assert.ThrowsExceptionAsync<Exception>(async () => await AmazonS3.DeleteObject(input, connection, options, default));
        StringAssert.Contains(ex.Message, "SecretAccessKey is required");
    }

    [TestMethod]
    public async Task DeleteSingleObject_Missing_Objects()
    {
        var input = new Input()
        {
            Objects = null,
            ActionOnObjectNotFound = NotExistsHandler.None,
        };

        var connection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = _accessKey,
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        var options = new Options()
        {
            Timeout = 1,
            ThrowErrorOnFailure = true,
            ErrorMessageOnFailure = ""
        };

        var ex = await Assert.ThrowsExceptionAsync<Exception>(async () => await AmazonS3.DeleteObject(input, connection, options, default));
        Assert.IsNotNull(ex);
        Assert.AreEqual("DeleteObject error: Input.Objects cannot be empty.", ex.Message);
    }

    [TestMethod]
    public async Task DeleteSingleObject_ThrowErrorOnFailure_False()
    {
        var key = Key("Foo");
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = key, VersionId = null } };

        var input = new Input()
        {
            Objects = objects,
            ActionOnObjectNotFound = NotExistsHandler.None,
        };

        var connection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = "",
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        var options = new Options()
        {
            Timeout = 1,
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = ""
        };

        var result = await AmazonS3.DeleteObject(input, connection, options, default);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsNotNull(result.Error.Message);
    }

    [TestMethod]
    public async Task DeleteSingleObject_CustomErrorMessage()
    {
        var key = Key("Foo");
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = key, VersionId = null } };

        var input = new Input()
        {
            Objects = objects,
            ActionOnObjectNotFound = NotExistsHandler.None,
        };

        var connection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = "",
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        var options = new Options()
        {
            Timeout = 1,
            ThrowErrorOnFailure = true,
            ErrorMessageOnFailure = "Custom error message"
        };

        var ex = await Assert.ThrowsExceptionAsync<Exception>(async () => await AmazonS3.DeleteObject(input, connection, options, default));
        Assert.IsTrue(ex.Message.Contains("Custom error message"));
    }

    [TestMethod]
    public void ErrorHandler_Handle_AmazonS3Exception_ThrowOnFailure()
    {
        // Arrange
        var deletedObjects = new List<SingleResultObject>();
        var exception = new AmazonS3Exception("Test S3 exception");

        // Act & Assert
        var ex = Assert.ThrowsException<AmazonS3Exception>(() =>
            ErrorHandler.Handle(exception, ThrowingOptions(), deletedObjects));
        Assert.IsTrue(ex.Message.Contains("Test S3 exception"));
    }

    [TestMethod]
    public void ErrorHandler_Handle_GenericException_ThrowOnFailure()
    {
        // Arrange
        var deletedObjects = new List<SingleResultObject>();
        var exception = new Exception("Test generic exception");

        // Act & Assert
        var ex = Assert.ThrowsException<Exception>(() =>
            ErrorHandler.Handle(exception, ThrowingOptions(), deletedObjects));
        Assert.IsTrue(ex.Message.Contains("Test generic exception"));
    }

    [TestMethod]
    public async Task DeleteMultipleObjects_PartialFailure()
    {
        var keys = new[] { Key("Key1.txt"), Key("NonExistentKey.txt"), Key("Key3.txt") };
        var objects = new[] {
            new S3ObjectArray { BucketName = _bucketName, Key = keys[0] },
            new S3ObjectArray { BucketName = "non-existent-bucket", Key = keys[1] },
            new S3ObjectArray { BucketName = _bucketName, Key = keys[2] }
        };

        // Create only the first and third objects
        var validObjects = new[] {
            new S3ObjectArray { BucketName = _bucketName, Key = keys[0] },
            new S3ObjectArray { BucketName = _bucketName, Key = keys[2] }
        };
        await CreateTestFiles(validObjects);

        var input = new Input()
        {
            Objects = objects,
            ActionOnObjectNotFound = NotExistsHandler.None,
        };

        var connection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = _accessKey,
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        var options = new Options()
        {
            Timeout = 1,
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = ""
        };

        var result = await AmazonS3.DeleteObject(input, connection, options, default);

        // Should return false due to partial failure, but still contain successfully deleted objects
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.DeletedObjects.Count > 0); // Some objects should have been deleted successfully
    }

    private async Task<S3ObjectArray[]> CreateTestFiles(S3ObjectArray[] array)
    {
        try
        {
            Directory.CreateDirectory(_tempDir);
            using var client = new AmazonS3Client(_accessKey, _secretAccessKey, RegionEndpoint.EUCentral1);

            var createdObjects = new List<S3ObjectArray>();

            foreach (var item in array)
            {
                var filePath = Path.Combine(_tempDir, item.Key);
                File.AppendAllText(filePath, $"{item.Key}");
                var putObjectRequest = new PutObjectRequest
                {
                    BucketName = item.BucketName,
                    Key = item.Key,
                    FilePath = filePath,
                };
                var response = await client.PutObjectAsync(putObjectRequest);
                createdObjects.Add(new S3ObjectArray
                {
                    BucketName = item.BucketName,
                    Key = item.Key,
                    VersionId = response.VersionId
                });
            }
            return createdObjects.ToArray();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    private async Task<bool> FileExistsInS3(string key)
    {
        using var client = new AmazonS3Client(_accessKey, _secretAccessKey, RegionEndpoint.EUCentral1);

        var request = new ListObjectsRequest
        {
            BucketName = _bucketName,
            Prefix = key,
        };
        ListObjectsResponse response = await client.ListObjectsAsync(request);
        return (response != null && response.S3Objects != null && response.S3Objects.Count > 0);
    }

    [TestMethod]
    public void Result_Constructor_Success()
    {
        // Arrange
        var deletedObjects = new List<SingleResultObject>
        {
            new SingleResultObject { BucketName = "test-bucket", Key = "test-key", VersionId = "v1" }
        };

        // Act
        var result = new Result(true, deletedObjects, null);

        // Assert
        Assert.IsTrue(result.Success);
        Assert.AreEqual(1, result.DeletedObjects.Count);
        Assert.IsNull(result.Error);
    }

    [TestMethod]
    public void Result_Constructor_WithError()
    {
        // Arrange
        var deletedObjects = new List<SingleResultObject>();
        var error = new Error
        {
            Message = "Test error message",
            AdditionalInfo = new List<SingleResultObject>()
        };

        // Act
        var result = new Result(false, deletedObjects, error);

        // Assert
        Assert.IsFalse(result.Success);
        Assert.AreEqual(0, result.DeletedObjects.Count);
        Assert.IsNotNull(result.Error);
        Assert.AreEqual("Test error message", result.Error.Message);
    }

    [TestMethod]
    public async Task DeleteObject_EmptyBucketName_ThrowsException()
    {
        // Arrange
        var objects = new[] { new S3ObjectArray { BucketName = "", Key = "test-key", VersionId = null } };

        var input = new Input()
        {
            Objects = objects,
            ActionOnObjectNotFound = NotExistsHandler.None,
        };

        var connection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = _accessKey,
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        var options = new Options()
        {
            Timeout = 1,
            ThrowErrorOnFailure = true,
            ErrorMessageOnFailure = ""
        };

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<Exception>(
            async () => await AmazonS3.DeleteObject(input, connection, options, default));
        Assert.IsTrue(ex.Message.Contains("BucketName cannot be null or empty"));
    }

    [TestMethod]
    public async Task DeleteObject_EmptyKey_ThrowsException()
    {
        // Arrange
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = "", VersionId = null } };

        var input = new Input()
        {
            Objects = objects,
            ActionOnObjectNotFound = NotExistsHandler.None,
        };

        var connection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = _accessKey,
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        var options = new Options()
        {
            Timeout = 1,
            ThrowErrorOnFailure = true,
            ErrorMessageOnFailure = ""
        };

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<Exception>(
            async () => await AmazonS3.DeleteObject(input, connection, options, default));
        Assert.IsTrue(ex.Message.Contains("Object Key cannot be null or empty"));
    }

    [TestMethod]
    public async Task DeleteObject_PartialFailure_CustomErrorMessage()
    {
        // Arrange
        var keys = new[] { Key("Key1.txt"), Key("Key2.txt") };
        var objects = new[] {
            new S3ObjectArray { BucketName = _bucketName, Key = keys[0] },
            new S3ObjectArray { BucketName = "non-existent-bucket", Key = keys[1] }
        };

        // Create only the first object
        var validObjects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = keys[0] } };
        await CreateTestFiles(validObjects);

        var customErrorMessage = "Custom partial failure message";
        var input = new Input()
        {
            Objects = objects,
            ActionOnObjectNotFound = NotExistsHandler.None,
        };

        var connection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = _accessKey,
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        var options = new Options()
        {
            Timeout = 1,
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = customErrorMessage
        };

        // Act
        var result = await AmazonS3.DeleteObject(input, connection, options, default);

        // Assert
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Message.Contains(customErrorMessage));
        Assert.IsTrue(result.DeletedObjects.Count > 0); // Some objects should have been deleted successfully
    }

    [TestMethod]
    public async Task DeleteObject_ZeroTimeout_HandlesGracefully()
    {
        // Arrange
        var key = Key("Key1.txt");
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = key, VersionId = null } };
        await CreateTestFiles(objects);

        var input = new Input()
        {
            Objects = objects,
            ActionOnObjectNotFound = NotExistsHandler.None,
        };

        var connection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = _accessKey,
            SecretAccessKey = _secretAccessKey,
            Region = Region.EuCentral1,
        };

        var options = new Options()
        {
            Timeout = 0, // Zero timeout
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = ""
        };

        // Act
        var result = await AmazonS3.DeleteObject(input, connection, options, default);

        // Assert - Should handle zero timeout gracefully
        // Result may succeed or fail depending on AWS response time, but shouldn't crash
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task DeleteObject_DefaultCredentialChainAuthentication()
    {
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = Key("DefaultChain.txt") } };
        await CreateTestFiles(objects);
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.DefaultCredentialChain,
            Region = Region.EuCentral1,
        };

        var result = await AmazonS3.DeleteObject(DefaultInput(objects), connection, NonThrowingOptions(), default);

        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.IsFalse(await FileExistsInS3(objects[0].Key));
    }

    [TestMethod]
    public async Task DeleteObject_AwsProfileAuthentication()
    {
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = Key("Profile.txt") } };
        await CreateTestFiles(objects);
        using var profile = new TemporaryAwsProfile(_accessKey!, _secretAccessKey!);
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuCentral1,
            ProfileName = profile.ProfileName,
            ProfilesLocation = profile.ProfilesLocation,
        };

        var result = await AmazonS3.DeleteObject(DefaultInput(objects), connection, NonThrowingOptions(), default);

        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.IsFalse(await FileExistsInS3(objects[0].Key));
    }

    [TestMethod]
    public async Task DeleteObject_AwsProfileDoesNotExist()
    {
        var objects = new[] { new S3ObjectArray { BucketName = _bucketName, Key = Key("Foo") } };
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuCentral1,
            ProfileName = "profile-that-does-not-exist",
        };

        var result = await AmazonS3.DeleteObject(DefaultInput(objects), connection, NonThrowingOptions(), default);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "profile-that-does-not-exist");
    }

    private static Input DefaultInput(S3ObjectArray[] objects) => new()
    {
        Objects = objects,
        ActionOnObjectNotFound = NotExistsHandler.None,
    };

    private static Options ThrowingOptions() => new()
    {
        Timeout = 30,
        ThrowErrorOnFailure = true,
        ErrorMessageOnFailure = "",
    };

    private static Options NonThrowingOptions() => new()
    {
        Timeout = 30,
        ThrowErrorOnFailure = false,
        ErrorMessageOnFailure = "",
    };
}
