using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;
using Frends.AmazonS3.ListObjectVersions.Definitions;

namespace Frends.AmazonS3.ListObjectVersions.Helpers;

internal static class AmazonS3Handler
{
    internal static async Task<Result> ListObjectVersions(
        IAmazonS3 client,
        Input input,
        Options options,
        CancellationToken cancellationToken)
    {
        var result = new Result();
        var request = new ListVersionsRequest
        {
            BucketName = input.BucketName,
            MaxKeys = options.MaxKeys,
            Prefix = string.IsNullOrWhiteSpace(options.Prefix) ? null : options.Prefix,
        };

        while (true)
        {
            var response = await client.ListVersionsAsync(request, cancellationToken).ConfigureAwait(false);
            result.Objects.AddRange(response.Versions.Select(entry => new BucketObjectVersions
            {
                BucketName = entry.BucketName,
                ETag = entry.ETag,
                Key = entry.Key,
                Version = entry.VersionId,
            }));

            if (response.IsTruncated != true) break;
            request.KeyMarker = response.NextKeyMarker;
            request.VersionIdMarker = response.NextVersionIdMarker;
        }

        return result;
    }

    internal static async Task CheckVersioningSetup(
        IAmazonS3 client,
        Input input,
        CancellationToken cancellationToken)
    {
        var response = await client
            .GetBucketVersioningAsync(
                new GetBucketVersioningRequest
                {
                    BucketName = input.BucketName,
                },
                cancellationToken)
            .ConfigureAwait(false);

        if (response.VersioningConfig.Status != VersionStatus.Enabled)
            throw new Exception("Versioning is not enabled on bucket.");
    }
}
