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
public class AwsCredentialsUnitTests : AwsS3TestBase
{
    private readonly string dir = Path.Combine(Environment.CurrentDirectory);

    [TestInitialize]
    public void Initialize()
    {
        Directory.CreateDirectory(Path.Combine(dir, "AWS"));
        Directory.CreateDirectory(Path.Combine(dir, "AWS", "Subfolder"));
        Directory.CreateDirectory(Path.Combine(dir, "AWS", "EmptyFolder"));

        File.AppendAllText(Path.Combine(dir, "AWS", "test1.txt"), "test1");
        File.AppendAllText(Path.Combine(dir, "AWS", "Subfolder", "subfile.txt"), "From subfolder.");
        File.AppendAllText(Path.Combine(dir, "AWS", "deletethis_awscreds.txt"), "Resource file deleted. (AWS Creds)");
        File.AppendAllText(Path.Combine(dir, "AWS", "overwrite_presign.txt"), "Not overwriten. (Presign)");
        File.AppendAllText(Path.Combine(dir, "AWS", "overwrite_awscreds.txt"), "Not overwriten. (AWS creds)");
    }

    [TestCleanup]
    public async Task CleanUp()
    {
        if (Directory.Exists(Path.Combine(dir, "AWS")))
            Directory.Delete(Path.Combine(dir, "AWS"), true);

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

    [DataTestMethod]
    [DataRow("Upload2023")]
    [DataRow("Upload2023/")]
    public async Task AWSCreds_Upload(string targetDirectory)
    {
        var input = NewInput(Path.Combine(dir, "AWS"), targetDirectory);

        var result = await AmazonS3.UploadObject(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);
        Assert.AreEqual(5, result.Objects.Count);
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.DebugLog);
        Assert.IsTrue(result.Objects.Any(x => x.Contains("deletethis_awscreds.txt")));
    }

    [TestMethod]
    public async Task AWSCreds_Upload_GatherDebugLog_False()
    {
        var input = NewInput(Path.Combine(dir, "AWS"));
        var options = DefaultOptions();
        var connection = DefaultConnection();
        connection.GatherDebugLog = false;

        var result = await AmazonS3.UploadObject(input, connection, options, CancellationToken.None);
        Assert.AreEqual(5, result.Objects.Count);
        Assert.IsTrue(result.Success);
        Assert.IsNull(result.DebugLog);
        Assert.IsTrue(result.Objects.Any(x => x.Contains("deletethis_awscreds.txt")));
    }

    [TestMethod]
    public async Task AWSCreds_Missing_ThrowErrorOnFailure_False()
    {
        var input = NewInput(Path.Combine(dir, "AWS"));
        var connection = DefaultConnection();
        connection.AccessKeyId = null;
        connection.SecretAccessKey = "";

        var result = await AmazonS3.UploadObject(input, connection, DefaultOptions(), CancellationToken.None);
        Assert.AreEqual(0, result.Objects.Count);
        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "AccessKeyId");
    }

    [TestMethod]
    public async Task AWSCreds_Missing_ThrowErrorOnFailure_True()
    {
        var input = NewInput(Path.Combine(dir, "AWS"));
        var connection = DefaultConnection();
        connection.AccessKeyId = null;
        connection.SecretAccessKey = "";
        var options = DefaultOptions();
        options.ThrowErrorOnFailure = true;

        await Assert.ThrowsExceptionAsync<ValidationException>(async () =>
            await AmazonS3.UploadObject(input, connection, options, CancellationToken.None));
    }

    [TestMethod]
    public async Task AWSCreds_UploadFromCurrentDirectoryOnly()
    {
        var input = NewInput(Path.Combine(dir, "AWS"));
        input.UploadFromCurrentDirectoryOnly = true;

        var result = await AmazonS3.UploadObject(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);
        Assert.AreEqual(4, result.Objects.Count);
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.DebugLog);
        Assert.IsTrue(result.Objects.Any(x => x.Contains("deletethis_awscreds.txt")));
    }

    [TestMethod]
    public async Task AWSCreds_Overwrite()
    {
        var input = NewInput(Path.Combine(dir, "AWS"));
        var connection = DefaultConnection();
        connection.Overwrite = true;

        var result = await AmazonS3.UploadObject(input, connection, DefaultOptions(), CancellationToken.None);
        Assert.AreEqual(5, result.Objects.Count);
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.DebugLog);
        Assert.IsTrue(result.Objects.Any(x => x.Contains("deletethis_awscreds.txt")));
    }

    [TestMethod]
    public async Task AWSCreds_PreserveFolderStructure()
    {
        var input = NewInput(Path.Combine(dir, "AWS"));
        input.PreserveFolderStructure = true;

        var result = await AmazonS3.UploadObject(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);
        Assert.AreEqual(5, result.Objects.Count);
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.DebugLog);
        Assert.IsTrue(result.Objects.Any(x => x.Contains("deletethis_awscreds.txt")));
    }

    [TestMethod]
    public async Task AWSCreds_ReturnListOfObjectKeys()
    {
        var input = NewInput(Path.Combine(dir, "AWS"));
        var connection = DefaultConnection();
        connection.ReturnListOfObjectKeys = true;
        connection.Overwrite = true;

        var result = await AmazonS3.UploadObject(input, connection, DefaultOptions(), CancellationToken.None);
        Assert.AreEqual(5, result.Objects.Count);
        Assert.IsFalse(result.Objects.Any(x => x.Contains("C:")));
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.DebugLog);
        Assert.IsTrue(result.Objects.Any(x => x.Contains("deletethis_awscreds.txt")));
    }

    [TestMethod]
    public async Task AWSCreds_DeleteSourceFile_Mask()
    {
        var fileName = "deletethis_awscreds.txt";
        var input = NewInput(Path.Combine(dir, "AWS"));
        input.FileMask = fileName;
        input.DeleteSource = true;

        var result = await AmazonS3.UploadObject(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);
        Assert.AreEqual(1, result.Objects.Count);
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.DebugLog);
        Assert.IsTrue(result.Objects.Any(x => x.Contains("deletethis_awscreds.txt")));
        Assert.IsFalse(File.Exists(Path.Combine(dir, "AWS", fileName)));
    }

    [TestMethod]
    public async Task AWSCreds_ThrowErrorIfNoMatch()
    {
        var input = NewInput(Path.Combine(dir, "AWS"));
        input.FileMask = "notafile*";
        var options = DefaultOptions();
        options.ThrowErrorIfNoMatch = true;
        options.ThrowErrorOnFailure = true;

        var ex = await Assert.ThrowsExceptionAsync<Exception>(async () =>
            await AmazonS3.UploadObject(input, DefaultConnection(), options, CancellationToken.None));
        Assert.IsTrue(ex.Message.Contains($"No files match the filemask '{input.FileMask}' within supplied path."));
    }

    [TestMethod]
    public async Task AWSCreds_ACLs()
    {
        // Public ACLs like PublicRead, PublicReadWrite and AuthenticatedRead are
        // excluded from automated unit tests due to security
        var acls = new List<ACLs>
            { ACLs.Private, ACLs.BucketOwnerRead, ACLs.BucketOwnerFullControl, ACLs.LogDeliveryWrite };

        foreach (var acl in acls)
        {
            var input = NewInput(Path.Combine(dir, "AWS"));
            var connection = DefaultConnection();
            connection.UseAcl = true;
            connection.Acl = acl;

            var result = await AmazonS3.UploadObject(input, connection, DefaultOptions(), CancellationToken.None);
            Assert.AreEqual(5, result.Objects.Count, acl + Environment.NewLine + result.DebugLog);
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.DebugLog);
            Assert.IsTrue(result.Objects.Any(x => x.Contains("deletethis_awscreds.txt")));

            await CleanUp();
            Initialize();
        }
    }

    [TestMethod]
    public async Task AWSCreds_Upload_ShouldNotThrow_IfEmptyFolder_AndThrowErrorIfNoMatchIsFalse()
    {
        var input = NewInput(Path.Combine(dir, "AWS", "EmptyFolder"));

        var result = await AmazonS3.UploadObject(input, DefaultConnection(), DefaultOptions(), CancellationToken.None);
        Assert.AreEqual(0, result.Objects.Count);
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.DebugLog);
    }

    [TestMethod]
    public async Task AWSCreds_Upload_ShouldThrow_IfEmptyFolder_AndThrowErrorIfNoMatchIsTrue()
    {
        var input = NewInput(Path.Combine(dir, "AWS", "EmptyFolder"));
        var options = DefaultOptions();
        options.ThrowErrorIfNoMatch = true;
        options.ThrowErrorOnFailure = true;

        var ex = await Assert.ThrowsExceptionAsync<Exception>(async () =>
            await AmazonS3.UploadObject(input, DefaultConnection(), options, CancellationToken.None));
        Assert.IsTrue(ex.Message.Contains("No files match the filemask '*' within supplied path."));
    }
}
