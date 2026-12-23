# SmartKidsGuard Backend

Backend for a child safety and location monitoring graduation project. Built with .NET 8, ASP.NET Core, EF Core and PostgreSQL.

## Features

- Parent, child and device management
- Location updates and safe zones
- Live updates with SignalR
- Scheduled processing with Hangfire
- Role-based authentication and notification integrations

## Setup

Install the .NET 8 SDK and PostgreSQL. Configure the database connection, JWT signing key and any external service credentials using environment variables or .NET user secrets. Supply Firebase credentials locally when using Firebase features. Credentials and user uploads are excluded.

```bash
dotnet restore SmartKidsGuard.API/SmartKidsGuard.API.sln
dotnet run --project SmartKidsGuard.API
```

Apply the EF Core migrations to your local database before running.
