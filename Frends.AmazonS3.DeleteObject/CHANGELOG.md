# Changelog

## [3.0.0] - 2026-12-29

### Added
- Added authentication types for AWS credentials: access key (with optional session token), default credential chain, assume role and AWS profile.
- Added `Undefined` to the Region options, which uses the region from the environment or AWS configuration.
- The Task now also targets .NET 10.

### Changed
- [Breaking] Renamed `AwsAccessKeyId` to `AccessKeyId` and `AwsSecretAccessKey` to `SecretAccessKey` in Connection.
- [Breaking] Added `AuthenticationType` to Connection. It defaults to `DefaultCredentialChain`; existing configurations that use access keys are migrated to `AccessKey`.
- [Breaking] Renamed Region `CnNorthWest1` to `CnNorthwest1`. Region now defaults to `Undefined` instead of `EuWest1`, and unknown regions no longer fall back to `EuWest1`.
- [Breaking] Error messages may change, for example for missing credentials, which are now reported by validation instead of the AWS SDK.

## [2.0.0] - 2026-01-07

### Added
- New Connection tab with AWS connection parameters (AwsAccessKeyId, AwsSecretAccessKey, Region)
- ThrowErrorOnFailure option in Options tab with default value true
- ErrorMessageOnFailure option in Options tab for custom error messages
- BucketName property in SingleResultObject class
- Error class with Message and AdditionalInfo properties

### Changed
- [Breaking] Moved AwsAccessKeyId, AwsSecretAccessKey, and Region from Input tab to Connection tab
- [Breaking] Moved NotExistsHandler from Options tab to Input tab and renamed to ActionOnObjectNotFound
- [Breaking] Renamed Result.Data property to Result.DeletedObjects
- [Breaking] Removed Success and Error properties from SingleResultObject class
- [Breaking] Updated Result class structure with new Error property

## [1.0.0] - 2023-02-20
### Added
- Initial implementation 
