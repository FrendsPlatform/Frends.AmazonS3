using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Frends.AmazonS3.CreateBucket.Definitions;

/// <summary>
/// Connection parameters.
/// </summary>
public class Connection
{
    /// <summary>
    /// Authentication type to use.
    /// </summary>
    /// <example>AccessKey</example>
    [DefaultValue(AuthenticationType.AccessKey)]
    public AuthenticationType AuthenticationType { get; set; }

    /// <summary>
    /// AWS S3 bucket's region. Undefined uses the region from the default AWS configuration.
    /// </summary>
    /// <example>EuCentral1</example>
    public Region Region { get; set; }

    /// <summary>
    /// AWS Access Key ID.
    /// </summary>
    /// <example>AKIAQWERTY7NJ5Q7NZ6Q</example>
    [DisplayFormat(DataFormatString = "Text")]
    public string AccessKeyId { get; set; }

    /// <summary>
    /// AWS Secret Access Key.
    /// </summary>
    /// <example>TVh5hgd3uGY/2CqH+Kkrrg3dadbXLsYe0jC3h+WD</example>
    [DisplayFormat(DataFormatString = "Text")]
    [PasswordPropertyText]
    public string SecretAccessKey { get; set; }

    /// <summary>
    /// Optional AWS session token for temporary credentials.
    /// </summary>
    /// <example>IQoJb3JpZ2luX2VjEXAMPLE</example>
    [DisplayFormat(DataFormatString = "Text")]
    [PasswordPropertyText]
    public string SessionToken { get; set; }

    /// <summary>
    /// ARN of the role to assume.
    /// </summary>
    /// <example>arn:aws:iam::123456789012:role/example-role</example>
    [DisplayFormat(DataFormatString = "Text")]
    public string RoleArn { get; set; }

    /// <summary>
    /// Session name for the assumed role.
    /// </summary>
    /// <example>frends-session</example>
    [DisplayFormat(DataFormatString = "Text")]
    public string RoleSessionName { get; set; }

    /// <summary>
    /// Optional external id used when assuming the role.
    /// </summary>
    /// <example>external-id-123</example>
    [DisplayFormat(DataFormatString = "Text")]
    public string ExternalId { get; set; }

    /// <summary>
    /// Optional duration of the assumed role session in seconds.
    /// </summary>
    /// <example>3600</example>
    public int? DurationSeconds { get; set; }

    /// <summary>
    /// Name of the AWS profile to use.
    /// </summary>
    /// <example>default</example>
    [DisplayFormat(DataFormatString = "Text")]
    public string ProfileName { get; set; }

    /// <summary>
    /// Optional path to the credentials file. Uses the default location when empty.
    /// </summary>
    /// <example>/home/user/.aws/credentials</example>
    [DisplayFormat(DataFormatString = "Text")]
    public string ProfilesLocation { get; set; }

    /// <summary>
    /// Access control list.
    /// </summary>
    /// <example>Acl.Private</example>
    [DefaultValue(Acls.Private)]
    public Acls Acl { get; set; }
}
