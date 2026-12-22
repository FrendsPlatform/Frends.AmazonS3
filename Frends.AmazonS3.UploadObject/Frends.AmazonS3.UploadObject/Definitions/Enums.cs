namespace Frends.AmazonS3.UploadObject.Definitions;

/// <summary>
/// AWS regions.
/// </summary>
public enum Region
{
#pragma warning disable CS1591 // AWS region(s). No need for specific XML.
    Undefined,
    AfSouth1,
    ApEast1,
    ApNortheast1,
    ApNortheast2,
    ApNortheast3,
    ApSouth1,
    ApSoutheast1,
    ApSoutheast2,
    CaCentral1,
    CnNorth1,
    CnNorthwest1,
    EuCentral1,
    EuNorth1,
    EuSouth1,
    EuWest1,
    EuWest2,
    EuWest3,
    MeSouth1,
    SaEast1,
    UsEast1,
    UsEast2,
    UsWest1,
    UsWest2
#pragma warning restore CS1591
}

/// <summary>
/// Authentication methods.
/// </summary>
public enum AuthenticationMethod
{
    /// <summary>
    /// AwsAccessKeyId+AwsSecretAccessKey.
    /// </summary>
    AwsCredentials,

    /// <summary>
    /// Pre-signed URL.
    /// </summary>
    PreSignedUrl
}

/// <summary>
/// AWS authentication types.
/// </summary>
public enum AuthenticationType
{
    /// <summary>
    /// Access key ID and secret access key, optionally with a session token.
    /// </summary>
    AccessKey,

    /// <summary>
    /// AWS default credential chain.
    /// </summary>
    DefaultCredentialChain,

    /// <summary>
    /// Assume an IAM role.
    /// </summary>
    AssumeRole,

    /// <summary>
    /// Named AWS profile.
    /// </summary>
    AwsProfile
}

/// <summary>
/// Access control list.
/// </summary>
public enum ACLs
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
    /// Both the object owner and the bucket owner get FULL_CONTROL over the object. If you specify this canned ACL when creating a bucket, Amazon S3 ignores it.
    /// </summary>
    BucketOwnerFullControl,

    /// <summary>
    /// The LogDelivery group gets WRITE and READ_ACP permissions on the bucket. For more information about logs, see (Logging requests using server access logging).
    /// </summary>
    LogDeliveryWrite
}
