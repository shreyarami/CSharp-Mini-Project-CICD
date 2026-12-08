# Integrated C# Mini Project with CI/CD

## Overview
A small .NET 8 console application that combines three modules: login validation, data processing, and report generation. GitHub Actions automatically restores, builds, tests, publishes, and uploads a delivery artifact.

## Modules
- **LoginService**: validates the demonstration username and password.
- **DataProcessor**: removes negative values and sorts the remaining values.
- **ReportService**: calculates count, total, and average and formats a summary.

## Run locally
Install the .NET 8 SDK, then run from the repository root:

```bash
dotnet restore MiniProject.sln
dotnet build MiniProject.sln
dotnet test MiniProject.sln
dotnet run --project src/MiniProject/MiniProject.csproj
```

Demo login: `admin` / `Admin@123`.

> This is a learning demonstration only. The credentials are hard-coded and are not suitable for a real application. Use secure password hashing and a protected identity store in production.

## CI/CD
The workflow is `.github/workflows/ci-cd.yml`. Push the repository to GitHub and use the `main` branch. Every push or pull request to `main` triggers restore, build, and tests. On successful completion, the application is published and uploaded as the `mini-project-publish` workflow artifact. Open the repository's **Actions** tab, select a successful run, and download the artifact.

## Delivery note
This workflow performs continuous integration and prepares a versioned-by-run delivery artifact. It does not deploy to a live server because no hosting target or deployment credentials were specified. A real deployment step can be added once the hosting platform and secrets are known.
