# RentIt - Equipment Rental Marketplace

## Overview
Equipment rental application using ASP.NET Core MVC and microservices.

## Technologies
.NET 10, SQL Server, EF Core, Ocelot, JWT, Docker,
Azure Service Bus, Redis, Azure Functions and GitHub Actions.

## Architecture

```mermaid
flowchart TD
    User --> MVC
    MVC --> Gateway
    Gateway --> ListingService
    Gateway --> BookingService
    Gateway --> DepositService
    ListingService --> ListingDB
    BookingService --> BookingDB
    DepositService --> DepositDB
    BookingService -.-> ServiceBus
    ServiceBus -.-> DepositService
    ListingService -.-> Redis
    MVC -.-> KeyVault
    MVC -.-> AppConfiguration
```

## Local Execution
Run each project in a separate terminal.

    dotnet run --project RentIt.csproj
    dotnet run --project ListingService --urls http://localhost:5195
    dotnet run --project BookingService --urls http://localhost:5274
    dotnet run --project DepositService --urls http://localhost:5027
    dotnet run --project RentItGateway --urls http://localhost:5236

## Application URLs
- MVC: http://localhost:5256
- Swagger: http://localhost:5236/swagger
- Listings UI: http://localhost:5256/Microservices

## Unit Testing
    dotnet test RentIt.Tests/RentIt.Tests.csproj

Results: 10 passed, 0 failed.

## DevOps
- GitHub feature branch
- GitHub Actions CI workflow
- Azure App Service CD workflow configuration
- Azure Key Vault and App Configuration packages

## Current Limitations
- Azure deployment and cloud integration testing pending.
- Redis uses local memory-cache fallback.
- Azure Functions build verification pending.
- Docker execution pending.
- Dependency security warnings remain.
- MVC API integration currently covers listing retrieval.
- SQL Server databases and matching JWT user secrets must be configured.
