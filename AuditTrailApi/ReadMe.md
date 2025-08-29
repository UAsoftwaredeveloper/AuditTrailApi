# Audit Trail API

## Overview
The Audit Trail API is a .NET 7-based application designed to track and log changes to entities in a system. It provides robust auditing capabilities, including tracking user actions, entity changes, and timestamps. The API is secured using JWT-based authentication and supports Swagger for API documentation.

## Features
- **Audit Logging**: Tracks changes to entities, including old and new values.
- **User Authentication**: Secured with JWT Bearer tokens.
- **Pagination**: Supports paginated retrieval of audit logs.
- **Error Handling**: Custom middleware for handling 404 and 500 errors.
- **Swagger Integration**: Provides interactive API documentation.

## Technologies Used
- **.NET 7**
- **Entity Framework Core** (SQL Server)
- **JWT Authentication**
- **Swagger** for API documentation
- **NLog** for logging

## Installation
1. Clone the repository.
2. Update the `appsettings.json` file with your database connection string and JWT settings.
3. Run the following commands to restore dependencies and build the project:

## Usage
1. Start the application:
2. Access the Swagger UI at `https://<your-host>/swagger` to explore the API.

## Key Endpoints
- **Create Audit**: Logs changes to an entity.
- **Get Recent Audits**: Retrieves a paginated list of recent audit logs.

## Dependencies
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.AspNetCore.Authentication.JwtBearer
- Swashbuckle.AspNetCore
- Newtonsoft.Json
- NLog

## License
This project is licensed under the MIT License.