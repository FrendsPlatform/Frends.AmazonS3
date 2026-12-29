# Changelog

## [4.0.0] - 2026-12-29
### Added
- Added authentication types for AWS credentials: access key (with optional session token), default credential chain, assume role and AWS profile.
- Added `Undefined` to the Region options, which uses the region from the environment or AWS configuration.
- The Task now also targets .NET 10.

### Changed
- **[Breaking]** Renamed `AwsAccessKeyId` to `AccessKeyId` and `AwsSecretAccessKey` to `SecretAccessKey` in Connection.
- **[Breaking]** Added `AuthenticationType` to Connection. It defaults to `DefaultCredentialChain`; existing configurations that use access keys are migrated to `AccessKey`.
- **[Breaking]** Renamed Region `CnNorthWest1` to `CnNorthwest1`. Region now defaults to `Undefined` instead of `AfSouth1`, and unknown regions no longer fall back to `EuWest1`.
- **[Breaking]** Error messages may change. Missing credentials and bucket name are now reported as validation errors (e.g. "Validation failed: ...") instead of "AWS credentials missing." and "Bucket name is missing.". With `ThrowErrorOnFailure` enabled and a custom `ErrorMessageOnFailure`, the original exception is wrapped in a new exception with the custom message. Cancellation is always rethrown.

## [3.0.0] - 2026-07-18
### Changed
- **[Breaking]** The parameter order of the ListObjects task has been updated to follow the standard Frends parameter order: Input, Connection, Options. This may require reconfiguring the task in existing processes.
- Added missing documentation examples for result and error output properties.

## [2.2.0] - 2026-06-16		
### Changed
- Updated AWSSDK.Core nuget package from 4.0.3.5 to 4.0.8
- Updated AWSSDK.S3 nuget package from 4.0.14.2 to 4.0.24.1
- Introduce more null checks to avoid unexpected exceptions

## [2.1.0] - 2025-12-29		
### Changed		  
- Updated AWS SDK version.		

## [2.0.0] - 2025-07-17

## [Breaking] Major refactoring with new class structure and error handling

### Added
- **Connection class**: New dedicated class for AWS connection parameters
  - `AwsAccessKeyId` - AWS access key ID for authentication
  - `AwsSecretAccessKey` - AWS secret access key for authentication  
  - `Region` - AWS region for the S3 service
- **Options class**: New class for task configuration options
  - `ThrowErrorOnFailure` - Boolean flag to control error throwing behavior (default: false)
  - `ErrorMessageOnFailure` - Custom error message for failures (default: empty string)
- **Error class**: New structured error handling
  - `Message` - Error message string
  - `AdditionalInfo` - Dynamic property for additional error context
- **ErrorHandler class**: New static utility class for centralized error handling
  - `Handle` method for consistent error processing across the task
- **Result.Success**: New boolean property indicating task execution success
- **Result.Error**: New error property for structured error information

### Changed
- **[Breaking]** Renamed `Source` class to `Input` class
- **[Breaking]** Moved AWS credentials from Input to Connection class:
  - `Input.AwsAccessKeyId` → `Connection.AwsAccessKeyId`
  - `Input.AwsSecretAccessKey` → `Connection.AwsSecretAccessKey`
  - `Input.Region` → `Connection.Region`
- **[Breaking]** Renamed `Result.ObjectList` to `Result.Objects`
- **[Breaking]** Task method signature now includes Connection and Options parameters
- Improved error handling with consistent error structure and configurable error behavior

## [1.0.0] - 2022-04-25
### Added
- Initial implementation
