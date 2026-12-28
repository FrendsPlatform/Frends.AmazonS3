using Frends.AmazonS3.UploadObject.Definitions;
using Frends.AmazonS3.UploadObject.Enums;
using Frends.AmazonS3.UploadObject.Tests.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Frends.AmazonS3.UploadObject.Tests;

/// <summary>
/// One test per authentication type that can be exercised without external setup.
/// AssumeRole is not covered because it requires a pre-configured IAM role.
/// PreSignedUrl is covered in <see cref="PreSignedUnitTests"/>.
/// </summary>
[TestClass]
public class AuthenticationTests : AwsS3TestBase
{
    private string dir = null!;

    [TestInitialize]
    public void Initialize()
    {
        dir = Path.Combine(Environment.CurrentDirectory, "AuthTests");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "auth.txt"), "auth test");
    }

    [TestCleanup]
    public void CleanUp()
    {
        if (Directory.Exists(dir))
            Directory.Delete(dir, true);
    }

    [TestMethod]
    public async Task ShouldUploadWithAccessKey()
    {
        var result = await Upload(DefaultConnection());

        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(1, result.Objects.Count);
    }

    [TestMethod]
    public async Task ShouldUploadWithDefaultCredentialChain()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.DefaultCredentialChain,
            Region = Region.EuCentral1,
        };
            var result = await Upload(connection);

            Assert.IsTrue(result.Success, result.Error?.Message);
            Assert.AreEqual(1, result.Objects.Count);
    }

    [TestMethod]
    public async Task ShouldUploadWithAwsProfile()
    {
        using var profile = new TemporaryAwsProfile(AccessKey!, SecretAccessKey!);
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuCentral1,
            ProfileName = profile.ProfileName,
            ProfilesLocation = profile.ProfilesLocation,
        };

        var result = await Upload(connection);

        Assert.IsTrue(result.Success, result.Error?.Message);
        Assert.AreEqual(1, result.Objects.Count);
    }

    [TestMethod]
    public async Task ShouldFailWhenAwsProfileDoesNotExist()
    {
        var connection = new Connection
        {
            AuthenticationType = AuthenticationType.AwsProfile,
            Region = Region.EuCentral1,
            ProfileName = "profile-that-does-not-exist",
        };

        var result = await Upload(connection);

        Assert.IsFalse(result.Success);
        StringAssert.Contains(result.Error.Message, "profile-that-does-not-exist");
    }

    private Task<Result> Upload(Connection connection) =>
        AmazonS3.UploadObject(NewInput(dir, $"AuthTests/{Guid.NewGuid():N}/"), connection, DefaultOptions(), CancellationToken.None);
}
