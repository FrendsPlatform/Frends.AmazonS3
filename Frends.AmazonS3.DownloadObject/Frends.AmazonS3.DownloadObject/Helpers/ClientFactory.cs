using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Amazon;
using Amazon.Runtime;
using Amazon.Runtime.CredentialManagement;
using Amazon.Runtime.Credentials;
using Amazon.S3;
using Frends.AmazonS3.DownloadObject.Definitions;
using Frends.AmazonS3.DownloadObject.Enums;

namespace Frends.AmazonS3.DownloadObject.Helpers;

internal static partial class ClientFactory
{
    internal static IAmazonS3 Create(Connection connection)
    {
        var config = new AmazonS3Config();

        var region = GetRegion(connection.Region);
        if (region != null) config.RegionEndpoint = region;

        var credentials = GetCredentials(connection);

        return credentials == null ? new AmazonS3Client(config) : new AmazonS3Client(credentials, config);
    }

    internal static RegionEndpoint GetRegion(Region region)
    {
        if (region == Region.Undefined) return null;

        var systemName = RegionNameRegex()
            .Replace(region.ToString(), "-")
            .ToLowerInvariant();
        return RegionEndpoint.GetBySystemName(systemName);
    }

    [GeneratedRegex("(?<=[a-z])(?=[A-Z0-9])")]
    private static partial Regex RegionNameRegex();

    private static AWSCredentials GetCredentials(Connection connection) => connection.AuthenticationType switch
    {
        AuthenticationType.DefaultCredentialChain => null,
        AuthenticationType.AccessKey => GetKeyCredentials(connection),
        AuthenticationType.AssumeRole => GetAssumeRoleCredentials(connection),
        AuthenticationType.AwsProfile => GetProfileCredentials(connection),
        AuthenticationType.PreSignedUrl => throw new InvalidOperationException("A client is not used with a pre-signed URL."),
        _ => throw new ArgumentOutOfRangeException(nameof(connection), connection.AuthenticationType, "Unsupported authentication type."),
    };

    private static AWSCredentials GetKeyCredentials(Connection connection) =>
        string.IsNullOrWhiteSpace(connection.SessionToken)
            ? new BasicAWSCredentials(connection.AccessKeyId, connection.SecretAccessKey)
            : new SessionAWSCredentials(connection.AccessKeyId, connection.SecretAccessKey, connection.SessionToken);

    [ExcludeFromCodeCoverage(Justification = "Can't test this")]
    private static AWSCredentials GetAssumeRoleCredentials(Connection connection)
    {
        var hasKey = !string.IsNullOrWhiteSpace(connection.AccessKeyId);
        var hasSecret = !string.IsNullOrWhiteSpace(connection.SecretAccessKey);
        if (hasKey != hasSecret)
            throw new ArgumentException("AccessKeyId and SecretAccessKey must be provided together.");

        var source = hasKey ? GetKeyCredentials(connection) : DefaultAWSCredentialsIdentityResolver.GetCredentials();

        return new AssumeRoleAWSCredentials(source, connection.RoleArn, connection.RoleSessionName, new AssumeRoleAWSCredentialsOptions
        {
            ExternalId = string.IsNullOrWhiteSpace(connection.ExternalId) ? null : connection.ExternalId,
            DurationSeconds = connection.DurationSeconds,
        });
    }

    private static AWSCredentials GetProfileCredentials(Connection connection)
    {
        var chain = string.IsNullOrWhiteSpace(connection.ProfilesLocation)
            ? new CredentialProfileStoreChain()
            : new CredentialProfileStoreChain(connection.ProfilesLocation);

        if (!chain.TryGetAWSCredentials(connection.ProfileName, out var credentials))
            throw new ArgumentException($"Could not load credentials for profile '{connection.ProfileName}'.");

        return credentials;
    }
}
