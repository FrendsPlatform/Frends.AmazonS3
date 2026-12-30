namespace Frends.AmazonS3.DeleteObject.Enums;

/// <summary>
/// How to handle nonexisting object.
/// </summary>
public enum NotExistsHandler
{
    /// <summary>
    /// Task doesn't check if the object exists before the delete operation. Each delete operation will return versionid and success = true unless an exception occurs.
    /// </summary>
    None,

    /// <summary>
    /// Each nonexisting object will return Success = false and an error message.
    /// </summary>
    Info,

    /// <summary>
    /// Throw an exception if the object doesn't exists. Task will check all objects listed in Input.Objects before continuing to delete process.
    /// </summary>
    Throw
}
