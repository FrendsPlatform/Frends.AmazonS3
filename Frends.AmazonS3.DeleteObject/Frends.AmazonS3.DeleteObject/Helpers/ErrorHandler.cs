using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using Amazon.S3;
using Frends.AmazonS3.DeleteObject.Definitions;

namespace Frends.AmazonS3.DeleteObject.Helpers;

/// <summary>
/// Helper class for handling errors in Amazon S3 operations.
/// </summary>
internal static class ErrorHandler
{
    /// <summary>
    /// Handles exceptions and returns appropriate Result object.
    /// </summary>
    /// <param name="initialException">The exception to handle</param>
    /// <param name="options">Task options that control whether failures are returned as a Result object or thrown.</param>
    /// <param name="deletedObjects">The list of successfully deleted objects</param>
    /// <param name="errorObjects">The list of objects that encountered errors during delete operation</param>
    /// <param name="errorExceptions">The list of exceptions that encountered during delete operation</param>
    /// <returns>Result object with appropriate success status</returns>
    internal static Result Handle(Exception initialException, Options options, List<SingleResultObject> deletedObjects, List<SingleResultObject> errorObjects = null, List<Exception> errorExceptions = null)
    {
        ArgumentNullException.ThrowIfNull(initialException);
        ArgumentNullException.ThrowIfNull(options);

        if (initialException is OperationCanceledException)
            ExceptionDispatchInfo.Capture(initialException).Throw();

        var combinedMessage = new StringBuilder()
            .AppendLine(options.ErrorMessageOnFailure)
            .AppendLine(initialException.Message);

        if (errorObjects?.Count > 0 && errorExceptions?.Count > 0)
        {
            combinedMessage.AppendLine("Failed items:");
            foreach (var (obj, ex) in errorObjects.Zip(errorExceptions, (o, e) => (o, e)))
            {
                combinedMessage.AppendLine($"- {obj.Key} (Bucket: {obj.BucketName}): {ex.Message}");
            }
        }

        if (options.ThrowErrorOnFailure)
        {
            if (initialException is AmazonS3Exception s3Ex)
            {
                throw new AmazonS3Exception(combinedMessage.ToString().Trim(), s3Ex.InnerException, s3Ex.ErrorType, s3Ex.ErrorCode, s3Ex.RequestId, s3Ex.StatusCode);
            }
            throw new Exception(combinedMessage.ToString().Trim(),
                errorExceptions?.Count == 1
                    ? errorExceptions[0]
                    : errorExceptions?.Count > 1
                        ? new AggregateException(errorExceptions)
                        : initialException);
        }

        return new Result(
            success: false,
            deletedObjects: deletedObjects,
            error: new Error
            {
                Message = combinedMessage.ToString().Trim(),
                AdditionalInfo = errorObjects
            });
    }
}
