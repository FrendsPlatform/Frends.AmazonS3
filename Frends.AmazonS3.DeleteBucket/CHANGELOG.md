# Changelog

## [3.0.0] - 2026-12-28
### Added
- Added authentication types for AWS credentials: access key (with optional session token), default credential chain, assume role and AWS profile.
- Added `Undefined` to the Region options, which uses the region from the environment or AWS configuration.
- The Task now also targets .NET 10.

### Changed
- **[Breaking Change]** Renamed `AwsAccessKeyId` to `AccessKeyId` and `AwsSecretAccessKey` to `SecretAccessKey` in Connection.
- **[Breaking Change]** Added `AuthenticationType` to Connection. It defaults to `DefaultCredentialChain`; existing configurations that use access keys are migrated to `AccessKey`.
- **[Breaking Change]** Renamed Region `CnNorthWest1` to `CnNorthwest1`. Region now defaults to `Undefined` instead of `AfSouth1`, and unknown regions no longer fall back to `EuWest1`.
- **[Breaking Change]** Error messages may change. When `ErrorMessageOnFailure` is empty, the error message is now the original exception message, without the default "Failed to delete the bucket." or "Unexpected error occurred while deleting the bucket." prefix. With `ThrowErrorOnFailure` enabled and no custom message, the original exception is rethrown instead of being wrapped in a new `Exception`.

## [2.2.0] - 2026-07-16
### Changed
- Made the task class static to comply with Frends task analyzer requirements (FT0004).

## [2.1.0] - 2025-12-29
### Changed
- Updated AWS SDK version.

## [2.0.0] - 2025-07-16

- **[Breaking]** Moved `Connection.BucketName` to `Input.BucketName` - update your processes to use the Input tab for bucket name configuration
- **[Breaking]** Added new `Options` parameter class with error handling configuration
- **[Breaking]** Updated Result class structure - removed `Data` property and added `Error` property for consistent error reporting
- Added `ThrowErrorOnFailure` option (default: false) to control exception throwing behavior
- Added `ErrorMessageOnFailure` option for custom error messages
- Updated project to target .NET 8.0 for improved performance and compatibility
- Enhanced XML documentation with better examples and descriptions

## [1.0.0] - 2023-07-31
### Added
- Initial implementation
