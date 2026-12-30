using System;
using System.IO;

namespace Frends.AmazonS3.ListObjectVersions.Tests.Helpers;

internal sealed class TemporaryAwsProfile : IDisposable
{
    public TemporaryAwsProfile(string accessKey, string secretKey)
    {
        ProfilesLocation = Path.Combine(Path.GetTempPath(), $"aws-credentials-{Guid.NewGuid():N}");

        try
        {
            var options = new FileStreamOptions
            {
                Mode = FileMode.CreateNew,
                Access = FileAccess.Write,
                Share = FileShare.None,
            };

            if (!OperatingSystem.IsWindows())
                options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;

            using var stream = new FileStream(ProfilesLocation, options);
            using var writer = new StreamWriter(stream);
            writer.WriteLine($"[{ProfileName}]");
            writer.WriteLine($"aws_access_key_id={accessKey}");
            writer.WriteLine($"aws_secret_access_key={secretKey}");
        }
        catch
        {
            if (File.Exists(ProfilesLocation))
                File.Delete(ProfilesLocation);

            throw;
        }
    }

    public string ProfileName { get; } = $"frends-test-{Guid.NewGuid():N}";

    public string ProfilesLocation { get; }

    public void Dispose()
    {
        File.Delete(ProfilesLocation);
    }
}
