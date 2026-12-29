namespace Frends.AmazonS3.DownloadObject.Enums;

/// <summary>
/// Handle existing file.
/// </summary>
public enum DestinationFileExistsActions
{
    /// <summary>
    /// Overwrite file.
    /// </summary>
    Overwrite,

    /// <summary>
    /// Skip this file and add a notification to return.
    /// </summary>
    Info,

    /// <summary>
    /// Stop the process.
    /// </summary>
    Error,
}
