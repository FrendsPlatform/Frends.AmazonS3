# Changelog

## [3.0.0] - 2026-12-21
### Changed
- **[Breaking Change]** Connection now has an Authentication type selection (access key, default credential chain, assume role or AWS profile). `AwsAccessKeyId` was renamed to `AccessKeyId` and `AwsSecretAccessKey` to `SecretAccessKey`; re-enter the same values in the renamed fields and choose the `AccessKey` authentication type.
- **[Breaking Change]** Region `CnNorthWest1` was renamed to `CnNorthwest1`, and a new `Undefined` region (uses the default AWS region configuration) was added.
- The Task now also supports .NET 10.

### Added
- Added session token, assume role and AWS profile authentication options to Connection.

### Fixed
- Fixed an issue where cancelling the Task did not stop the bucket existence check.
- Fixed an issue where cancelling the Task was reported as an ordinary failure instead of a cancellation.

## [2.0.0] - 2025-06-24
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