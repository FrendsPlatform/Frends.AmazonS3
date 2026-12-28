namespace Frends.AmazonS3.CreateBucket.Enums;

/// <summary>
/// Access control list.
/// </summary>
public enum Acls
{
    /// <summary>
    /// Owner gets FULL_CONTROL. No one else has access rights (default).
    /// </summary>
    Private,

    /// <summary>
    /// Owner gets FULL_CONTROL. The AllUsers group (see Who is a grantee?) gets READ access.
    /// </summary>
    PublicRead,

    /// <summary>
    /// Owner gets FULL_CONTROL. The AllUsers group gets READ and WRITE access. Granting this on a bucket is generally not recommended.
    /// </summary>
    PublicReadWrite,

    /// <summary>
    /// Owner gets FULL_CONTROL. Amazon EC2 gets READ access to GET an Amazon Machine Image (AMI) bundle from Amazon S3.
    /// </summary>
    AuthenticatedRead,

    /// <summary>
    /// Owner gets FULL_CONTROL. The AuthenticatedUsers group gets READ access.
    /// </summary>
    BucketOwnerRead,

    /// <summary>
    /// Both the object owner and the bucket owner get FULL_CONTROL over the object. If you specify this canned Acl when creating a bucket, Amazon S3 ignores it.
    /// </summary>
    BucketOwnerFullControl,

    /// <summary>
    /// The LogDelivery group gets WRITE and READ_ACP permissions on the bucket. For more information about logs, see (Logging requests using server access logging).
    /// </summary>
    LogDeliveryWrite,
}
