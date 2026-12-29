using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Frends.AmazonS3.DownloadObject.Definitions;
using Frends.AmazonS3.DownloadObject.Enums;
using Frends.AmazonS3.DownloadObject.Tests.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Frends.AmazonS3.DownloadObject.Tests;

[TestClass]
public class UnitTests : AwsS3TestBase
{
    private string runId;
    private string prefix;
    private string localRoot;
    private string downloadDir;
    private string testFilesDir;

    private Connection defaultConnection = new();
    private Input defaultInput = new();
    private Options defaultOptions = new();

    [TestInitialize]
    public async Task Initialize()
    {
        runId = Guid.NewGuid().ToString("N");
        prefix = $"DownloadTest-{runId}/";
        localRoot = Path.Combine(Path.GetTempPath(), $"frends-s3-download-{runId}");
        downloadDir = Path.Combine(localRoot, "Download");
        testFilesDir = Path.Combine(localRoot, "DownloadTestFiles");

        defaultConnection = new Connection()
        {
            AuthenticationType = AuthenticationType.AccessKey,
            AccessKeyId = AccessKey,
            SecretAccessKey = SecretAccessKey,
            Region = Region.EuCentral1,
        };

        defaultOptions = new Options()
        {
            DeleteSourceObject = true,
            ThrowErrorIfNoMatch = true,
            ActionOnExistingFile = DestinationFileExistsActions.Overwrite,
            FileLockedRetries = 0,
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = string.Empty,
        };

        defaultInput = new Input()
        {
            BucketName = BucketName,
            SourceDirectory = prefix,
            SearchPattern = "*",
            DownloadFromCurrentDirectoryOnly = true,
            TargetDirectory = downloadDir,
        };

        await CreateTestFiles();
    }

    [TestCleanup]
    public async Task CleanUp()
    {
        if (Directory.Exists(localRoot))
            Directory.Delete(localRoot, true);

        await DeleteTestObjects();
    }

    [TestMethod]
    public async Task PreSignedURL_DownloadFile_Test()
    {
        var connection = PreSignedConnection(CreatePreSignedUrl($"{prefix}Testfile.txt"));

        var result = await AmazonS3.DownloadObject(defaultInput, connection, defaultOptions, CancellationToken.None);
        Assert.IsNotNull(result.Objects);
        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(1, result.Objects.Count);
        Assert.IsTrue(result.Objects.Any(x => x.ObjectName != null));
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Testfile.txt")));
    }

    [TestMethod]
    public async Task PreSignedURL_Overwrite_Exists_Test()
    {
        var connection = PreSignedConnection(CreatePreSignedUrl($"{prefix}Overwrite.txt"));

        var result = await AmazonS3.DownloadObject(defaultInput, connection, defaultOptions, CancellationToken.None);
        Assert.IsNotNull(result.Objects);
        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(1, result.Objects.Count);
        Assert.IsTrue(result.Objects.Any(x => x.ObjectName != null));
        Assert.IsTrue(result.Objects.Any(x => x.Overwritten.Equals(true)));
        Assert.IsTrue(CompareFiles());
    }

    [TestMethod]
    public async Task PreSignedURL_Info_Exists_Test()
    {
        var connection = PreSignedConnection(CreatePreSignedUrl($"{prefix}Overwrite.txt"));
        var options = CopyOptions(action: DestinationFileExistsActions.Info);

        var result = await AmazonS3.DownloadObject(defaultInput, connection, options, CancellationToken.None);
        Assert.IsNotNull(result.Objects);
        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(1, result.Objects.Count);
        Assert.IsTrue(result.Objects.Any(x => x.ObjectName != null));
        Assert.IsTrue(result.Objects.Any(x => x.Info.Contains("Object skipped because file already exists in destination")));
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Overwrite.txt")));
        Assert.IsFalse(CompareFiles());
    }

    [TestMethod]
    public async Task PreSignedURL_Error_Exists_Test()
    {
        await File.WriteAllTextAsync(Path.Combine(downloadDir, "Testfile.txt"), "I exist");
        var connection = PreSignedConnection(CreatePreSignedUrl($"{prefix}Testfile.txt"));
        var options = CopyOptions(action: DestinationFileExistsActions.Error);

        var result = await AmazonS3.DownloadObject(defaultInput, connection, options, CancellationToken.None);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Message.Contains("already exists"), result.Error.Message);
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Testfile.txt")));
    }

    [TestMethod]
    public async Task PreSignedURL_MissingURL_Test()
    {
        var connection = PreSignedConnection(string.Empty);

        var result = await AmazonS3.DownloadObject(defaultInput, connection, defaultOptions, CancellationToken.None);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        StringAssert.Contains(result.Error.Message, "Validation failed");
        StringAssert.Contains(result.Error.Message, nameof(Connection.PreSignedUrl));
    }

    [TestMethod]
    public async Task PreSignedURL_MissingDestinationDirectory_Test()
    {
        var connection = PreSignedConnection(CreatePreSignedUrl($"{prefix}Testfile.txt"));
        var input = CopyInput(targetDirectory: string.Empty);

        var result = await AmazonS3.DownloadObject(input, connection, defaultOptions, CancellationToken.None);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Message.Contains("The value cannot be an empty string."), result.Error.Message);
    }

    [TestMethod]
    public async Task AWSCreds_DownloadFiles_TestAllDestinationFileExistsActions_Test()
    {
        var destinationFileExistsActions = new List<DestinationFileExistsActions>() { DestinationFileExistsActions.Overwrite, DestinationFileExistsActions.Info, DestinationFileExistsActions.Error };

        foreach (var action in destinationFileExistsActions)
        {
            Directory.Delete(downloadDir, true);

            var options = CopyOptions(action: action, deleteSource: false);
            var input = CopyInput(currentDirectoryOnly: false);

            var result = await AmazonS3.DownloadObject(input, defaultConnection, options, CancellationToken.None);
            Assert.IsNotNull(result.Objects, $"method: {action}");
            Assert.IsTrue(result.Success, $"method: {action}, {result.Error?.Message}");
            Assert.AreEqual(4, result.Objects.Count, $"method: {action}");
            Assert.IsTrue(result.Objects.Any(x => x.ObjectName != null), $"method: {action}");
            Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "DownloadFromCurrentDirectoryOnly.txt")), $"method: {action}");
        }
    }

    [TestMethod]
    public async Task AWSCreds_DownloadFiles_Info_Exists_Test()
    {
        var options = CopyOptions(action: DestinationFileExistsActions.Info);
        var input = CopyInput(currentDirectoryOnly: false);

        var result = await AmazonS3.DownloadObject(input, defaultConnection, options, CancellationToken.None);
        Assert.IsNotNull(result.Objects);
        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(4, result.Objects.Count);
        Assert.IsTrue(result.Objects.Any(x => x.ObjectName != null));
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Overwrite.txt")));
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Testfile.txt")));
        Assert.IsFalse(CompareFiles());
    }

    [TestMethod]
    public async Task AWSCreds_DownloadFiles_Error_Exists_Test()
    {
        var options = CopyOptions(action: DestinationFileExistsActions.Error);

        var result = await AmazonS3.DownloadObject(defaultInput, defaultConnection, options, CancellationToken.None);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Message.Contains("already exists"), result.Error.Message);
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Overwrite.txt")));
        Assert.IsFalse(CompareFiles());
    }

    [TestMethod]
    public async Task AWSCreds_DeleteSource_Test()
    {
        Directory.Delete(downloadDir, true);
        var options = CopyOptions(deleteSource: true);

        var result = await AmazonS3.DownloadObject(defaultInput, defaultConnection, options, CancellationToken.None);
        Assert.IsNotNull(result.Objects);
        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(3, result.Objects.Count);
        Assert.IsTrue(result.Objects.Any(x => x.ObjectName != null));
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Overwrite.txt")));
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Testfile.txt")));

        var remaining = await ListTestObjects();
        Assert.AreEqual(1, remaining.Count, string.Join(", ", remaining));
        Assert.AreEqual($"{prefix}DownloadFromCurrentDirectoryOnly/DownloadFromCurrentDirectoryOnly.txt", remaining[0]);
    }

    [TestMethod]
    public async Task AWSCreds_Pattern_Test()
    {
        Directory.Delete(downloadDir, true);
        var input = CopyInput(searchPattern: "Testfi*");

        var result = await AmazonS3.DownloadObject(input, defaultConnection, defaultOptions, CancellationToken.None);
        Assert.IsNotNull(result.Objects);
        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(1, result.Objects.Count);
        Assert.IsTrue(result.Objects.Any(x => x.ObjectName != null));
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Testfile.txt")));
        Assert.IsFalse(File.Exists(Path.Combine(downloadDir, "Overwrite.txt")));
        Assert.IsFalse(File.Exists(Path.Combine(downloadDir, "DownloadFromCurrentDirectoryOnly.txt")));
    }

    [TestMethod]
    public async Task AWSCreds_DownloadFromCurrentDirectoryOnly_Test()
    {
        Directory.Delete(downloadDir, true);
        var input = CopyInput(currentDirectoryOnly: true);

        var result = await AmazonS3.DownloadObject(input, defaultConnection, defaultOptions, CancellationToken.None);
        Assert.IsNotNull(result.Objects);
        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(3, result.Objects.Count);
        Assert.IsTrue(result.Objects.Any(x => x.ObjectName != null));
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Overwrite.txt")));
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Testfile.txt")));
        Assert.IsFalse(File.Exists(Path.Combine(downloadDir, "DownloadFromCurrentDirectoryOnly.txt")));
    }

    [TestMethod]
    public async Task AWSCreds_ThrowErrorIfNoMatch_Test()
    {
        var input = CopyInput(searchPattern: "nofile");

        var result = await AmazonS3.DownloadObject(input, defaultConnection, defaultOptions, CancellationToken.None);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Message.Contains("No matches found with search pattern"), result.Error.Message);
    }

    [TestMethod]
    public async Task AccessKey_MissingCredentials_FailsValidation()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AccessKey,
            Region = Region.EuCentral1,
        };

        var result = await AmazonS3.DownloadObject(defaultInput, connection, defaultOptions, CancellationToken.None);
        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, nameof(Connection.AccessKeyId));
        StringAssert.Contains(result.Error.Message, nameof(Connection.SecretAccessKey));
    }

    [TestMethod]
    public async Task DownloadObject_DefaultCredentialChainAuthentication()
    {
        Directory.Delete(downloadDir, true);
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.DefaultCredentialChain,
            Region = Region.EuCentral1,
        };

        var result = await AmazonS3.DownloadObject(defaultInput, connection, CopyOptions(deleteSource: false), CancellationToken.None);
        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(3, result.Objects.Count);
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Testfile.txt")));
    }

    [TestMethod]
    public async Task DownloadObject_AwsProfileAuthentication()
    {
        Directory.Delete(downloadDir, true);
        using var profile = new TemporaryAwsProfile(AccessKey, SecretAccessKey);
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuCentral1,
            ProfileName = profile.ProfileName,
            ProfilesLocation = profile.ProfilesLocation,
        };

        var result = await AmazonS3.DownloadObject(defaultInput, connection, CopyOptions(deleteSource: false), CancellationToken.None);
        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(3, result.Objects.Count);
        Assert.IsTrue(File.Exists(Path.Combine(downloadDir, "Testfile.txt")));
    }

    [TestMethod]
    public async Task DownloadObject_AwsProfileDoesNotExist()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuCentral1,
            ProfileName = "profile-that-does-not-exist",
        };

        var result = await AmazonS3.DownloadObject(defaultInput, connection, defaultOptions, CancellationToken.None);
        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "profile-that-does-not-exist");
    }

    [TestMethod]
    public async Task DownloadObject_NullOptions_Throws()
    {
        await Assert.ThrowsExceptionAsync<ArgumentNullException>(() => AmazonS3.DownloadObject(defaultInput, defaultConnection, null, CancellationToken.None));
    }

    private static Connection PreSignedConnection(string url) => new()
    {
        AuthenticationType = AuthenticationType.PreSignedUrl,
        PreSignedUrl = url,
    };

    private Connection InvalidKeyConnection() => new()
    {
        AuthenticationType = AuthenticationType.AccessKey,
        AccessKeyId = "invalid",
        SecretAccessKey = SecretAccessKey,
        Region = Region.EuCentral1,
    };

    private Options CopyOptions(
        DestinationFileExistsActions? action = null,
        bool? deleteSource = null,
        bool? throwOnFailure = null,
        string errorMessage = null) => new()
    {
        ActionOnExistingFile = action ?? defaultOptions.ActionOnExistingFile,
        DeleteSourceObject = deleteSource ?? defaultOptions.DeleteSourceObject,
        ThrowErrorIfNoMatch = defaultOptions.ThrowErrorIfNoMatch,
        FileLockedRetries = defaultOptions.FileLockedRetries,
        ThrowErrorOnFailure = throwOnFailure ?? defaultOptions.ThrowErrorOnFailure,
        ErrorMessageOnFailure = errorMessage ?? defaultOptions.ErrorMessageOnFailure,
    };

    private Input CopyInput(
        string searchPattern = null,
        bool? currentDirectoryOnly = null,
        string targetDirectory = null) => new()
    {
        BucketName = defaultInput.BucketName,
        SourceDirectory = defaultInput.SourceDirectory,
        SearchPattern = searchPattern ?? defaultInput.SearchPattern,
        DownloadFromCurrentDirectoryOnly = currentDirectoryOnly ?? defaultInput.DownloadFromCurrentDirectoryOnly,
        TargetDirectory = targetDirectory ?? defaultInput.TargetDirectory,
    };

    private AmazonS3Client CreateS3Client() => new(AccessKey, SecretAccessKey, RegionEndpoint.EUCentral1);

    private string CreatePreSignedUrl(string key)
    {
        using var client = CreateS3Client();
        GetPreSignedUrlRequest request = new()
        {
            BucketName = BucketName,
            Key = key,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.AddMinutes(2),
        };
        return client.GetPreSignedURL(request);
    }

    private async Task CreateTestFiles()
    {
        Directory.CreateDirectory(downloadDir);
        Directory.CreateDirectory(Path.Combine(testFilesDir, "DownloadFromCurrentDirectoryOnly"));

        var existingFile = Path.Combine(downloadDir, "Overwrite.txt");
        var overwriteFile = Path.Combine(testFilesDir, "Overwrite.txt");
        var testFile = Path.Combine(testFilesDir, "Testfile.txt");
        var subDirectoryFile = Path.Combine(testFilesDir, "DownloadFromCurrentDirectoryOnly", "DownloadFromCurrentDirectoryOnly.txt");
        var pdfFile = Path.Combine(AppContext.BaseDirectory, "Test.pdf");

        await File.WriteAllTextAsync(existingFile, "To Be Overwriten");
        await File.WriteAllTextAsync(overwriteFile, $"Overwrite complete {DateTime.UtcNow}");
        await File.WriteAllTextAsync(testFile, $"Test {DateTime.UtcNow}");
        await File.WriteAllTextAsync(subDirectoryFile, $"This should exists if DownloadFromCurrentDirectoryOnly = true.  {DateTime.UtcNow}");

        using var client = CreateS3Client();
        var uploads = new Dictionary<string, string>
        {
            [$"{prefix}Overwrite.txt"] = overwriteFile,
            [$"{prefix}Testfile.txt"] = testFile,
            [$"{prefix}Test.pdf"] = pdfFile,
            [$"{prefix}DownloadFromCurrentDirectoryOnly/DownloadFromCurrentDirectoryOnly.txt"] = subDirectoryFile,
        };

        foreach (var upload in uploads)
            await client.PutObjectAsync(new PutObjectRequest { BucketName = BucketName, Key = upload.Key, FilePath = upload.Value });
    }

    private bool CompareFiles()
    {
        var mainFile = File.ReadAllText(Path.Combine(downloadDir, "Overwrite.txt"));
        return mainFile.Contains("Overwrite complete") && !mainFile.Contains("To Be Overwriten");
    }

    private async Task<List<string>> ListTestObjects()
    {
        using var client = CreateS3Client();
        var response = await client.ListObjectsV2Async(new ListObjectsV2Request { BucketName = BucketName, Prefix = prefix });
        return (response.S3Objects ?? new List<S3Object>()).Select(o => o.Key).ToList();
    }

    private async Task DeleteTestObjects()
    {
        using var client = CreateS3Client();
        foreach (var key in await ListTestObjects())
            await client.DeleteObjectAsync(BucketName, key);
    }
}
