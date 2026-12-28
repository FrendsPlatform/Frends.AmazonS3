using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Frends.AmazonS3.UploadObject.Attributes;
using Frends.AmazonS3.UploadObject.Enums;

namespace Frends.AmazonS3.UploadObject.Definitions;

/// <summary>
/// Connection parameters.
/// </summary>
public class Connection
{
    /// <summary>
    /// AWS authentication method.
    /// </summary>
    /// <example>DefaultCredentialChain</example>
    [DefaultValue(AuthenticationType.DefaultCredentialChain)]
    public AuthenticationType AuthenticationType { get; set; }
        = AuthenticationType.DefaultCredentialChain;

    /// <summary>
    /// A pre-signed URL allows you to grant temporary access to users who don't have permission to directly run AWS operations in your account.
    /// Only one object is uploaded when using a pre-signed URL.
    /// </summary>
    /// <example>https://bucket.s3.region.amazonaws.com/object/file.txt?X-Amz-Expires=120&amp;X-Amz-Algorithm...</example>
    [PasswordPropertyText]
    [DisplayFormat(DataFormatString = "Text")]
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.PreSignedUrl)]
    [RequiredIf(nameof(AuthenticationType), AuthenticationType.PreSignedUrl)]
    public string PreSignedUrl { get; set; }

    /// <summary>
    /// AWS S3 bucket's region. Undefined uses the region from the environment or AWS configuration.
    /// </summary>
    /// <example>EuNorth1</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AccessKey, AuthenticationType.DefaultCredentialChain, AuthenticationType.AssumeRole, AuthenticationType.AwsProfile)]
    public Region Region { get; set; }

    /// <summary>
    /// AWS access key ID used for authentication.
    /// In AssumeRole mode it is optional and used as source credentials to call STS.
    /// </summary>
    /// <example>AKIAIOSFODNN7EXAMPLE</example>
    [DisplayFormat(DataFormatString = "Text")]
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AccessKey, AuthenticationType.AssumeRole)]
    [RequiredIf(nameof(AuthenticationType), AuthenticationType.AccessKey)]
    public string AccessKeyId { get; set; }

    /// <summary>
    /// AWS Secret Access Key used for authentication.
    /// In AssumeRole mode it is optional (but required if access key ID is given) and used as source credentials to call STS.
    /// </summary>
    /// <example>your-secret-access-key</example>
    [DisplayFormat(DataFormatString = "Text")]
    [PasswordPropertyText(true)]
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AccessKey, AuthenticationType.AssumeRole)]
    [RequiredIf(nameof(AuthenticationType), AuthenticationType.AccessKey)]
    public string SecretAccessKey { get; set; }

    /// <summary>
    /// AWS Session Token used with temporary credentials.
    /// In AssumeRole mode it is optional and used as source credentials to call STS.
    /// </summary>
    /// <example>your-session-token</example>
    [DisplayFormat(DataFormatString = "Text")]
    [PasswordPropertyText(true)]
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AccessKey, AuthenticationType.AssumeRole)]
    public string SessionToken { get; set; }

    /// <summary>
    /// ARN of the IAM role to assume.
    /// </summary>
    /// <example>arn:aws:iam::123456789012:role/IntegrationRole</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AssumeRole)]
    [RequiredIf(nameof(AuthenticationType), AuthenticationType.AssumeRole)]
    public string RoleArn { get; set; }

    /// <summary>
    /// Name identifying the assumed role session. Visible in CloudTrail logs.
    /// Must be 2-64 characters long and may contain letters, digits and the characters _=,.@-
    /// </summary>
    /// <example>FrendsSession</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AssumeRole)]
    [DefaultValue("FrendsSession")]
    [RequiredIf(nameof(AuthenticationType), AuthenticationType.AssumeRole)]
    public string RoleSessionName { get; set; } = "FrendsSession";

    /// <summary>
    /// External ID used when assuming a role in another AWS account.
    /// Provide this value if required by the target role's trust policy.
    /// </summary>
    /// <example>customer-external-id</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AssumeRole)]
    public string ExternalId { get; set; }

    /// <summary>
    /// Requested duration of the assumed role session in seconds (900-43200).
    /// Leave empty to use the SDK default (3600 seconds).
    /// The value cannot exceed the maximum session duration configured on the role,
    /// otherwise STS returns an error. With role chaining the maximum is 3600 seconds.
    /// </summary>
    /// <example>3600</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AssumeRole)]
    [Range(900, 43200)]
    public int? DurationSeconds { get; set; }

    /// <summary>
    /// Name of the AWS credentials profile to use.
    /// </summary>
    /// <example>production</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AwsProfile)]
    [RequiredIf(nameof(AuthenticationType), AuthenticationType.AwsProfile)]
    public string ProfileName { get; set; }

    /// <summary>
    /// Optional path to the shared AWS credentials file.
    /// If empty, the AWS SDK uses its default profile locations,
    /// including the shared credentials and config files.
    /// If specified, the SDK searches the specified credentials file.
    /// </summary>
    /// <example>C:\Users\User\.aws\credentials</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AwsProfile)]
    public string ProfilesLocation { get; set; }

    /// <summary>
    /// Use Multipart upload?
    /// This is a method used to asynchronously initiate a multipart upload for a large object (file size over 5 GB) to Amazon S3.
    /// Multipart upload breaks the object into smaller parts, which are uploaded independently in parallel.
    /// Ignored when using a pre-signed URL.
    /// </summary>
    /// <example>true</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AccessKey, AuthenticationType.DefaultCredentialChain, AuthenticationType.AssumeRole, AuthenticationType.AwsProfile)]
    [DefaultValue(true)]
    public bool UseMultipartUpload { get; set; }

    /// <summary>
    /// Return object keys from S3 in prefix/filename-format. Ignored when using a pre-signed URL.
    /// </summary>
    /// <example>false</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AccessKey, AuthenticationType.DefaultCredentialChain, AuthenticationType.AssumeRole, AuthenticationType.AwsProfile)]
    public bool ReturnListOfObjectKeys { get; set; }

    /// <summary>
    /// Set to true to overwrite object(s) with the same path and name (object key). Ignored when using a pre-signed URL.
    /// </summary>
    /// <example>false</example>
    [UIHint(nameof(AuthenticationType), "", AuthenticationType.AccessKey, AuthenticationType.DefaultCredentialChain, AuthenticationType.AssumeRole, AuthenticationType.AwsProfile)]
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
    /// Access control list. Enabled when UseAcl is true.
    /// </summary>
    /// <example>Private</example>
    [UIHint(nameof(UseAcl), "", true)]
    public ACLs Acl { get; set; }

    /// <summary>
    /// Maximum time (in seconds) to wait for a single network operation
    /// receiving data) before it is aborted. Applies to the AWS S3 client requests as well as
    /// pre-signed URL uploads. Without a bound, a stalled connection (e.g. dropped packets, a
    /// network partition, or an unresponsive endpoint) can hang indefinitely instead of failing
    /// with a clear error.
    /// </summary>
    /// <example>100</example>
    [DefaultValue(100)]
    [Range(1, int.MaxValue)]
    public int NetworkTimeoutInSeconds { get; set; } = 100;
}
