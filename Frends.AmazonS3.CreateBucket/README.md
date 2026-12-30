# Frends.AmazonS3.CreateBucket
Frends Task for creating a new bucket to AWS S3.

[![Build status](https://github.com/FrendsPlatform/Frends.AmazonS3/actions/workflows/CreateBucket.yml/badge.svg)](https://github.com/FrendsPlatform/Frends.AmazonS3/actions/workflows/CreateBucket.yml)
![Code Coverage](https://app-github-custom-badges.azurewebsites.net/Badge?key=FrendsPlatform/Frends.AmazonS3/Frends.AmazonS3.CreateBucket|main)
[![Repository License](https://img.shields.io/github/license/FrendsPlatform/Frends.AmazonS3?label=License)](https://github.com/FrendsPlatform/Frends.AmazonS3/blob/main/LICENSE)

# Installing

You can install the Task via frends UI Task View.

## Building

Rebuild the project

`dotnet build`

Run tests

"s3:CreateBucket" and "s3:DeleteBucket" action permissions required.
`dotnet test`

Create a NuGet package

`dotnet pack --configuration Release`