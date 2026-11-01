# ViewContact – Contact Management System

## Project Overview

ViewContact is a web-based Contact Management System developed using ASP.NET Core MVC and .NET 10. The application is designed to manage contact information through a structured, maintainable, and layered architecture.

This project demonstrates practical implementation of ASP.NET Core MVC, Entity Framework Core, SQL Server, dependency injection, validation, error handling, logging, and unit testing.

## Features

- Admin login interface
- Contact management with Create, Read, Update, and Delete (CRUD) operations
- Server-side validation
- Success and error messages for user actions
- Logging and exception handling
- Entity Framework Core database integration
- Layered architecture for separation of concerns
- Unit testing using xUnit and Moq

## Technologies Used

- **Framework:** .NET 10, ASP.NET Core MVC
- **Programming Language:** C#
- **Database:** SQL Server
- **ORM:** Entity Framework Core
- **Architecture:** Layered architecture
- **Dependency Injection:** Built-in ASP.NET Core DI
- **Unit Testing:** xUnit
- **Mocking:** Moq
- **Development Tool:** Visual Studio

## Project Architecture

The solution is organized into three main projects:

### 1. ViewContact.Web
Handles the MVC presentation layer, controllers, views, and web application configuration.

### 2. ViewContact.Bussiness
Contains the business logic and service layer, keeping application rules separate from the presentation layer.

### 3. ViewContact.DataAccess
Handles database access, Entity Framework Core configuration, entities, and repository implementations.

### 4. ViewContact.Tests
Contains unit tests for verifying application business logic using xUnit and Moq.

## Prerequisites

- Visual Studio with the .NET 10 SDK
- SQL Server or SQL Server Express
- SQL Server Management Studio (SSMS), recommended
- Entity Framework Core tools

## Database Configuration

1. Configure the SQL Server connection string in `appsettings.json`.
2. Ensure that the configured SQL Server instance is available.
3. Apply the Entity Framework Core migrations to create or update the database.

Update the connection string according to your local SQL Server configuration before running the application.

## Running the Application

1. Clone or download the repository.
2. Open the solution in Visual Studio.
3. Restore NuGet packages.
4. Configure the database connection string.
5. Apply the database migrations if required.
6. Set `ViewContact.Web` as the startup project.
7. Run the application using Visual Studio.

## Running Unit Tests

1. Open **Test Explorer** in Visual Studio.
2. Build the solution.
3. Run all tests in `ViewContact.Tests`.
4. Review the test results in Test Explorer.

## Purpose

This project is a hands-on .NET development project intended to demonstrate practical skills in ASP.NET Core MVC, clean separation of responsibilities, database integration, testing, and maintainable application development.