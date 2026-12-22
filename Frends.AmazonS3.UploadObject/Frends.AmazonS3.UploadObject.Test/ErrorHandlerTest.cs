using Frends.AmazonS3.UploadObject.Definitions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Frends.AmazonS3.UploadObject.Tests;

[TestClass]
public class ErrorHandlerTest
{
    private static readonly Input TestInput = new()
    {
        SourceDirectory = "/nonexistent/source/directory",
        BucketName = "example-bucket",
    };

    private static readonly Connection TestConnection = new()
    {
        AuthenticationMethod = AuthenticationMethod.AwsCredentials,
        AuthenticationType = AuthenticationType.DefaultCredentialChain,
        Region = Region.EuCentral1,
    };

    [TestMethod]
    public async Task Handle_ThrowErrorOnFailureTrue_Throws()
    {
        var options = new Options { ThrowErrorOnFailure = true, ErrorMessageOnFailure = string.Empty };

        await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => AmazonS3.UploadObject(TestInput, TestConnection, options, CancellationToken.None));
    }

    [TestMethod]
    public async Task Handle_ThrowErrorOnFailureTrue_UsesCustomMessage()
    {
        var options = new Options { ThrowErrorOnFailure = true, ErrorMessageOnFailure = "Custom message" };

        var ex = await Assert.ThrowsExceptionAsync<Exception>(
            () => AmazonS3.UploadObject(TestInput, TestConnection, options, CancellationToken.None));

        Assert.AreEqual("Custom message", ex.Message);
    }

    [TestMethod]
    public async Task Handle_ThrowErrorOnFailureFalse_ReturnsErrorResult()
    {
        var options = new Options { ThrowErrorOnFailure = false, ErrorMessageOnFailure = "Custom message" };

        var result = await AmazonS3.UploadObject(TestInput, TestConnection, options, CancellationToken.None);

        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        StringAssert.StartsWith(result.Error.Message, "Custom message: ");
    }
}
