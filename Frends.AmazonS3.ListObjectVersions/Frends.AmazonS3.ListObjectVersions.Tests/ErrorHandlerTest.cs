using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using Amazon.S3;
using NUnit.Framework;

namespace Frends.AmazonS3.ListObjectVersions.Tests;

[TestFixture]
public class ErrorHandlerTest : TestBase
{
    private const string CustomErrorMessage = "CustomErrorMessage";

    [Test]
    public void Should_Throw_Original_Error_When_ThrowErrorOnFailure_Is_True()
    {
        var ex = Assert.ThrowsAsync<AmazonS3Exception>((Func<Task>)(() =>
            AmazonS3.ListObjectVersions(DefaultInput(), DefaultConnection(), DefaultOptions(), CancellationToken.None)));
        Assert.That(ex, Is.Not.Null);
    }

    [Test]
    public async Task Should_Return_Failed_Result_When_ThrowErrorOnFailure_Is_False()
    {
        var options = DefaultOptions();
        options.ThrowErrorOnFailure = false;
        var result =
            await AmazonS3.ListObjectVersions(DefaultInput(), DefaultConnection(), options, CancellationToken.None);
        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.AdditionalInfo, Is.InstanceOf<AmazonS3Exception>());
    }

    [Test]
    public void Should_Use_Custom_ErrorMessageOnFailure()
    {
        var options = DefaultOptions();
        options.ErrorMessageOnFailure = CustomErrorMessage;
        var ex = Assert.ThrowsAsync<Exception>((Func<Task>)(() =>
            AmazonS3.ListObjectVersions(DefaultInput(), DefaultConnection(), options, CancellationToken.None)));
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex.Message, Is.EqualTo(CustomErrorMessage));
        Assert.That(ex.InnerException, Is.InstanceOf<AmazonS3Exception>());
    }
}
