using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Frends.AmazonS3.UploadObject.Definitions;

/// <summary>
/// Connection parameters.
/// </summary>
public class Connection
{
    /// <summary>
    /// Authentication method to use when connecting to AWS S3 bucket. Options are pre-signed URL, or AWS Access Key ID+AWS Secret Access Key.
    /// </summary>
    /// <example>PreSignedURL</example>
    [DefaultValue(AuthenticationMethod.AwsCredentials)]
    public AuthenticationMethod AuthenticationMethod { get; set; }

    /// <summary>
    /// A pre-signed URL allows you to grant temporary access to users who don't have permission to directly run AWS operations in your account.
    /// Enabled when using PreSignedURL.
    /// </summary>
    /// <example>"https://bucket.s3.region.amazonaws.com/object/file.txt?X-Amz-Expires=120X-Amz-Algorithm...</example>
    [PasswordPropertyText]
    [DisplayFormat(DataFormatString = "Text")]
    [UIHint(nameof(AuthenticationMethod), "", AuthenticationMethod.PreSignedUrl)]
    public string PreSignedUrl { get; set; }

    #region AWSCredentials

    /// <summary>
    /// Use Multipart upload?
    /// This is a method used to asynchronously initiate a multipart upload for a large object (file size over 5 GB) to Amazon S3.
    /// Multipart upload breaks the object into smaller parts, which are uploaded independently in parallel.
    /// </summary>
    /// <example>true</example>
    [UIHint(nameof(AuthenticationMethod), "", AuthenticationMethod.AwsCredentials)]
    [DefaultValue(true)]
    public bool UseMultipartUpload { get; set; }

    /// <summary>
    /// How to authenticate to AWS when using AWSCredentials.
    /// </summary>
    /// <example>AccessKey</example>
    [DefaultValue(AuthenticationType.AccessKey)]
    [UIHint(nameof(AuthenticationMethod), "", AuthenticationMethod.AwsCredentials)]
    public AuthenticationType AuthenticationType { get; set; }

    /// <summary>
    /// AWS Access Key ID. Optional when using AssumeRole; if omitted, the default credential chain is used as the source credentials.
    /// </summary>
    /// <example>AKIAQWERTY7NJ5Q7NZ6Q</example>
    [DisplayFormat(DataFormatString = "Text")]
    [PasswordPropertyText]
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AccessKey, AuthenticationType.AssumeRole)]
    public string AccessKeyId { get; set; }

    /// <summary>
    /// AWS Secret Access Key. Optional when using AssumeRole; must be given together with AccessKeyId.
    /// </summary>
    /// <example>TVh5hgd3uGY/2CqH+Kkrrg3dadbXLsYe0jC3h+WD</example>
    [DisplayFormat(DataFormatString = "Text")]
    [PasswordPropertyText]
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AccessKey, AuthenticationType.AssumeRole)]
    public string SecretAccessKey { get; set; }

    /// <summary>
    /// Optional AWS session token for temporary credentials.
    /// </summary>
    /// <example>IQoJb3JpZ2luX2VjEXAMPLEsessiontoken</example>
    [DisplayFormat(DataFormatString = "Text")]
    [PasswordPropertyText]
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AccessKey, AuthenticationType.AssumeRole)]
    public string SessionToken { get; set; }

    /// <summary>
    /// ARN of the role to assume.
    /// </summary>
    /// <example>arn:aws:iam::123456789012:role/UploadRole</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AssumeRole)]
    public string RoleArn { get; set; }

    /// <summary>
    /// Name for the assumed role session.
    /// </summary>
    /// <example>FrendsUploadSession</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AssumeRole)]
    public string RoleSessionName { get; set; }

    /// <summary>
    /// Optional external ID required by the role's trust policy.
    /// </summary>
    /// <example>external-id-123</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AssumeRole)]
    public string ExternalId { get; set; }

    /// <summary>
    /// Optional duration of the assumed role session in seconds.
    /// </summary>
    /// <example>3600</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AssumeRole)]
    public int? DurationSeconds { get; set; }

    /// <summary>
    /// Name of the AWS profile to use.
    /// </summary>
    /// <example>default</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AwsProfile)]
    public string ProfileName { get; set; }

    /// <summary>
    /// Optional path to the credentials file containing the profile.
    /// </summary>
    /// <example>/home/user/.aws/credentials</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AwsProfile)]
    public string ProfilesLocation { get; set; }

    /// <summary>
    /// AWS S3 bucket's region. Undefined uses the region from the environment or AWS configuration. Enabled when using AWSCredentials.
    /// </summary>
    /// <example>EuCentral1</example>
    [UIHint(nameof(AuthenticationMethod), "", AuthenticationMethod.AwsCredentials)]
    public Region Region { get; set; }

    #endregion AWSCredentials

    #region options

    /// <summary>
    /// Return object keys from S3 in prefix/filename-format. Enabled when using AWSCredentials.
    /// </summary>
    /// <example>false</example>
    [UIHint(nameof(AuthenticationMethod), "", AuthenticationMethod.AwsCredentials)]
    public bool ReturnListOfObjectKeys { get; set; }

    /// <summary>
    /// Set to true to overwrite object(s) with the same path and name (object key). Enabled when using AWSCredentials.
    /// </summary>
    /// <example>false</example>
    [UIHint(nameof(AuthenticationMethod), "", AuthenticationMethod.AwsCredentials)]
    public bool Overwrite { get; set; }

    /// <summary>
    /// Whether to gather AWS SDK debug log.
    /// Please note that AWS SDK logging is not thread-safe and can pollute log output for tasks that run in parallel.
    /// It is recommended to disable debug logging in production.
    /// </summary>
    /// <example>false</example>
    [DefaultValue(false)]
    public bool GatherDebugLog { get; set; }

    /// <summary>
    /// Specifies the size (in MB) of individual parts into which large files are divided when Connection.UseMultipartUpload = true.
    /// Each part is limited to a minimum of 5 MB and a maximum of 5 TB in Amazon S3.
    /// Recommended part sizes typically range from 10 MB to 100 MB for optimal performance.
    /// </summary>
    /// <example>10</example>
    [DefaultValue(10)]
    public long PartSize { get; set; } = 10;

    /// <summary>
    /// Enable/disable an AWS S3 access control list.
    /// Not supported when using multipart upload (Connection.UseMultipartUpload = true).
    /// </summary>
    /// <example>false</example>
    [DefaultValue(false)]
    public bool UseAcl { get; set; }

    /// <summary>
    /// Access control list. Enabled when UseACL is true.
    /// </summary>
    /// <example>Private</example>
    [UIHint(nameof(UseAcl), "", true)]
    public ACLs Acl { get; set; }

    /// <summary>
    /// Maximum time (in seconds) to wait for a single network operation (connecting, sending, or
    /// receiving data) before it is aborted. Applies to the AWS S3 client requests as well as
    /// pre-signed URL uploads. Without a bound, a stalled connection (e.g. dropped packets, a
    /// network partition, or an unresponsive endpoint) can hang indefinitely instead of failing
    /// with a clear error.
    /// </summary>
    /// <example>100</example>
    [DefaultValue(100)]
    [Range(1, int.MaxValue)]
    public int NetworkTimeoutInSeconds { get; set; } = 100;

    #endregion options

}
