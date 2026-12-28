# Changelog

## [3.0.0] - 2026-12-28
### Added
- Added authentication types for AWS credentials: access key (with optional session token), default credential chain, assume role and AWS profile.
- Added `Undefined` to the Region options, which uses the region from the environment or AWS configuration.
- Connection fields required by the selected authentication type are validated before the request is sent.
- Added migration for the new Connection fields (migration.json).
- The Task now also targets .NET 10.

### Changed
- **[Breaking Change]** Renamed `AwsAccessKeyId` to `AccessKeyId` and `AwsSecretAccessKey` to `SecretAccessKey` in Connection.
- **[Breaking Change]** Added `AuthenticationType` to Connection. It defaults to `DefaultCredentialChain`; existing configurations that use access keys are migrated to `AccessKey`.
- **[Breaking Change]** Renamed Region `CnNorthWest1` to `CnNorthwest1`. Region now defaults to `Undefined` instead of `AfSouth1`, and unknown regions no longer fall back to `EuWest1`.

## [2.0.0]
### Changed
- [Breaking] Created Input tab and moved Connection.BucketName to Input
  - To upgrade to the new version, add the same value in the same field now on the Input tab as it was on the Connection tab
- ACL renamed to Acl in Connection
- [Breaking] Connection.ObjectLockEnabledForBucket moved to Options and renamed ObjectLockEnabled
  - To upgrade to the new version, add the same value in the renamed field now on the Options tab as it was on the Connection tab.
- Refactored CreateBucket.cs to align with harmonized input/options model
- Updated target framework from .NET 6 to .NET 8

### Added
- Created Options definition file
- Added ThrowErrorOnFailure to Options
- Added ErrorMessageOnFailure to Options
- Added BucketName to Result
- Added Error to Result
- Added migrations file

## [1.0.0] - 2023-07-28
### Added
- Initial implementation
