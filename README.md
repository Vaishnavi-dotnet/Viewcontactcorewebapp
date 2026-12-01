
# ViewContactCoreWebApp

## Overview

ViewContactCoreWebApp is an ASP.NET Core MVC web application developed to manage contact information through a web-based interface.

The application follows a layered architecture to maintain separation of concerns, improve maintainability, and support scalability.

This project also demonstrates practical implementation of software testing, code quality analysis, Continuous Integration (CI), Continuous Deployment (CD), and automated deployment using GitHub Actions.

The application is hosted on a local Windows Server using Internet Information Services (IIS).

## Technologies Used

| Technology | Purpose |
|---|---|
| ASP.NET Core MVC | Web application development |
| C# | Programming language |
| .NET 10 | Application framework |
| SQL Server | Database |
| Entity Framework Core | Database operations |
| HTML, CSS, JavaScript | Frontend development |
| NUnit | Unit and integration testing |
| Coverlet | Code coverage collection |
| SonarQube Cloud | Code quality analysis |
| Git | Version control |
| GitHub | Source code management |
| GitHub Actions | CI/CD automation |
| YAML | Workflow configuration |
| Self-hosted Runner | Executes GitHub Actions workflows |
| IIS | Application hosting and deployment |

## Project Architecture

The application follows a layered architecture.

```text
ViewContactCoreWebApp
│
├── ViewContactCoreWebApp.Web
│   ├── Controllers
│   ├── Views
│   ├── Models
│   └── Program.cs
│
├── ViewContactCoreWebApp.Business
│   ├── Interfaces
│   └── Services
│
├── ViewContactCoreWebApp.DataAccess
│   ├── Context
│   ├── Repositories
│   └── Configurations
│
└── ViewContactCoreWebApp.Tests
    ├── UnitTests
    └── IntegrationTests
```

### Layer Responsibilities

**1. Web Layer**
- Handles HTTP requests and responses.
- Provides the MVC user interface.
- Manages controllers and views.
- Communicates with the Business layer.

**2. Business Layer**
- Contains application business logic.
- Implements business services.
- Coordinates application operations.

**3. Data Access Layer**
- Handles database connectivity.
- Uses Entity Framework Core.
- Performs database operations.

**4. Test Layer**
- Contains unit and integration tests.
- Validates application functionality.
- Measures code coverage.

## Application Features

The application provides contact management functionality.

Implemented features include:

- Contact management.
- Create contact records.
- View contact information.
- Update contact details.
- Delete contact records.
- SQL Server database integration.
- Layered architecture.

## Software Testing

NUnit is used to implement automated testing.

### Unit Testing

Unit tests validate individual application components and business logic independently.

### Integration Testing

Integration tests validate interactions between different application components.

### Code Coverage

Coverlet is used to collect code coverage information during test execution.

Code coverage results help identify tested and untested portions of the application.

## Code Quality Analysis

SonarQube Cloud is integrated into the development workflow to analyze code quality.

Implemented activities include:

- Static code analysis.
- Code quality inspection.
- Code coverage integration.
- Pull Request analysis.
- Identification of potential code issues.

SonarQube Cloud helps maintain code quality and improves overall application maintainability.

## CI/CD Implementation

GitHub Actions is used to automate the build, testing, and deployment process.

The project uses YAML-based workflow configuration files to define CI/CD activities.

### Continuous Integration (CI)

The CI workflow automates the following activities:

1. Detects code changes pushed to GitHub.
2. Checks out the latest source code.
3. Restores NuGet dependencies.
4. Builds the application.
5. Executes NUnit automated tests.
6. Collects code coverage using Coverlet.
7. Publishes test and coverage results.
8. Performs SonarQube Cloud code quality analysis.

### Continuous Deployment (CD)

The CD workflow automates deployment to the local IIS hosting environment.

Deployment activities include:

1. Executes the deployment workflow.
2. Uses a GitHub Actions self-hosted runner.
3. Publishes the ASP.NET Core application.
4. Transfers the published output to the IIS deployment directory.
5. Deploys the application to the local server.
6. Makes the updated application available through IIS.

## GitHub Actions Self-hosted Runner

A self-hosted GitHub Actions runner is configured on the local Windows machine.

Runner details:

- Runner type: Self-hosted
- Operating system: Windows
- Runner directory: C:\actions-runner
- Runner pool/group: ViewContactPool

The self-hosted runner allows GitHub Actions workflows to execute deployment tasks directly on the local Windows hosting environment.

This enables automated deployment without requiring an external hosting platform.

## IIS Hosting and Deployment

The application is hosted locally using Internet Information Services (IIS).

### Hosting Configuration

| Configuration | Value |
|---|---|
| Hosting Server | Local Windows Server |
| Web Server | IIS |
| Deployment Directory | C:\inetpub\ViewContact |
| Application URL | http://localhost:8085/ |
| Deployment Method | GitHub Actions |
| Runner | Self-hosted Windows Runner |

### Manual Deployment

The initial deployment was performed manually.

The application was published and configured in IIS to verify that the application could run successfully in the local hosting environment.

### Automated Deployment

After validating the manual deployment, GitHub Actions was configured to automate the deployment process.

The self-hosted runner executes the deployment workflow and updates the application hosted in IIS.

## CI/CD Workflow

The overall implementation follows this process:

```text
Developer
    |
    v
Git Push / Pull Request
    |
    v
GitHub Repository
    |
    v
GitHub Actions Workflow
    |
    v
Build Application
    |
    v
Run NUnit Tests
    |
    v
Collect Coverlet Coverage
    |
    v
SonarQube Cloud Analysis
    |
    v
Publish Application
    |
    v
Self-hosted GitHub Runner
    |
    v
Local Windows Server
    |
    v
IIS Deployment
    |
    v
Application Available
http://localhost:8085/
```

## Running the Application Locally

### Prerequisites

- Visual Studio
- .NET 10 SDK
- SQL Server
- SQL Server Management Studio
- Git

### Steps

**1. Clone the repository**

```bash
git clone <repository-url>
```

**2. Open the solution**

Open the solution in Visual Studio.

**3. Configure the database**

Update the local database connection string in the application configuration.

**4. Restore dependencies**

```bash
dotnet restore
```

**5. Build the application**

```bash
dotnet build
```

**6. Run automated tests**

```bash
dotnet test
```

**7. Run the application**

Set the Web project as the startup project and run it using Visual Studio.

## DevOps Tools and Practices

The project demonstrates practical experience with the following DevOps concepts:

- Git and GitHub version control.
- GitHub Actions workflow automation.
- YAML-based pipeline configuration.
- Continuous Integration.
- Continuous Deployment.
- NUnit automated testing.
- Unit and integration testing.
- Coverlet code coverage.
- SonarQube Cloud static code analysis.
- Pull Request code quality analysis.
- Self-hosted GitHub Actions runners.
- IIS application hosting.
- Manual and automated deployment.
- Automated application publishing.

## Project Status

The application has been successfully hosted on the local Windows server using IIS.

### Implemented and Verified

- ASP.NET Core MVC application development.
- Layered application architecture.
- SQL Server integration.
- NUnit unit testing.
- Integration testing.
- Coverlet code coverage.
- SonarQube Cloud integration.
- Code quality analysis.
- GitHub Actions CI/CD workflows.
- YAML workflow configuration.
- Self-hosted GitHub Actions runner.
- Initial manual IIS deployment.
- Automated IIS deployment.
- Application accessibility verification.

## Future Enhancements

- Extend automated unit and integration tests.
- Improve code coverage.
- Enhance SonarQube quality gates.
- Introduce additional CI/CD pipeline stages.
- Implement automated deployment to Azure App Service.
- Integrate application monitoring and logging.
- Improve application security.

---

## Project Summary

**Project:** ViewContactCoreWebApp

**Framework:** ASP.NET Core MVC (.NET 10)

**Architecture:** Layered Architecture

**Database:** SQL Server

**Testing:** NUnit

**Code Coverage:** Coverlet

**Code Quality:** SonarQube Cloud

**CI/CD:** GitHub Actions

**Pipeline Configuration:** YAML

**Deployment Agent:** Self-hosted GitHub Actions Runner

**Hosting:** Local Windows Server / IIS

**Application URL:** http://localhost:8085/

**Deployment Approach:** Initial Manual Deployment followed by Automated CI/CD Deployment.
