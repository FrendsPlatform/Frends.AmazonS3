# Changelog

## [2.0.0] - 2026-12-30

### Added

- Added authentication types for AWS credentials: access key (with optional session token), default credential chain, assume role and AWS profile.
- Added `Undefined` to the Region options, which uses the region from the environment or AWS configuration.
- The Task now also targets .NET 10.

### Changed

- **[Breaking]** Renamed `AwsAccessKeyId` to `AccessKeyId` and `AwsSecretAccessKey` to `SecretAccessKey` in Connection.
- **[Breaking]** Added `AuthenticationType` to Connection. It defaults to `DefaultCredentialChain`; existing configurations that use access keys are migrated to `AccessKey`.
- **[Breaking]** Renamed Region `CnNorthWest1` to `CnNorthwest1`. Region now defaults to `Undefined` instead of `AfSouth1`, and unknown regions no longer fall back to `EuWest1`.
- **[Breaking]** Error messages may change. Missing credentials and bucket name are now reported as validation errors (e.g. "Validation failed: ...") instead of "AWS credentials missing.". With `ThrowErrorOnFailure` enabled and no custom `ErrorMessageOnFailure`, the original exception is rethrown instead of being wrapped in a new `Exception`. Cancellation is always rethrown.
## [1.2.0] - 2026-07-17

### Fixed

- Updated package copyright metadata to comply with Frends platform standards

## [1.1.0] - 2026-02-23

### Fixed

- Ensure FrendsTaskMetadata.json is included in NuGet package

## [1.0.0] - 2026-02-04

### Added

- Initial implementation