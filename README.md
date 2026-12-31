# YuvaIntern C# Software Developer Internship Submission

This repository contains a five-week learning submission aligned with the YuvaIntern task brief.

## Contents
- Week 1: Inventory Management System requirements and architecture design (documented in the report).
- Week 2: Student Management CRUD console application.
- Week 3: MSTest unit tests covering validation, CRUD behaviour, duplicate IDs and file logging.
- Week 4: Performance analysis and optimization rationale (Dictionary-based ID lookup).
- Week 5: Integrated application and GitHub Actions CI pipeline.

## Requirements
- .NET 8 SDK
- Internet access on first test run to restore MSTest NuGet packages

## Run the console application
```bash
dotnet run --project src/StudentManagement/StudentManagement.csproj
```

## Run unit tests
```bash
dotnet test tests/StudentManagement.Tests/StudentManagement.Tests.csproj
```

## CI/CD
The workflow at `.github/workflows/dotnet-ci.yml` restores, builds and tests on pushes and pull requests to `main`. On pushes to `main`, it publishes the application and uploads the publish output as a workflow artifact.

## Design notes and limitations
The console app uses in-memory storage, so records reset when the application exits. A text log is written to the application's working output directory. The report includes the Week 1 inventory architecture exercise separately, as requested by the brief.
