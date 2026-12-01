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

Results: 12 passed, 0 failed.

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
## NuGet Vulnerability Analysis

GitHub Copilot assisted in identifying vulnerable
transitive dependencies.

| Package | Version | Severity |
|---|---|---|
| NuGet.Packaging | 6.12.1 | Low |
| NuGet.Protocol | 6.12.1 | Low |
| System.Security.Cryptography.Pkcs | 9.0.11 | Moderate and High |

Dependency upgrades and security remediation are pending.

All 12 xUnit tests passed successfully after refactoring.
## Milestone 4 - AI Integration

### GitHub Copilot
- Code generation and refactoring
- Unit test generation
- Dependency vulnerability analysis
- Technical documentation
- 12 unit tests passed

### MCP Integration
- ListingService provides equipment rental listings.
- BookingService manages rental bookings.
- DepositService manages deposit records.
- Ocelot API Gateway routes requests to microservices.
- Each microservice uses a separate SQL Server database.
- JWT authentication protects API endpoints.
- Equipment and booking retrieval tested successfully.

### Local RAG
- Keyword-based retrieval from README documentation.
- MCP search_documentation tool retrieves relevant context.
- GitHub Copilot generates grounded answers.
- Local retrieval and answer generation tested.

### Responsible AI
See docs/ResponsibleAI.md.

### Cloud Limitations
Microsoft Foundry agent deployment remains pending
because an active Azure subscription is unavailable.

## Milestone 2 - Redis Cache Verification

- Redis 8.0.5 installed using Ubuntu WSL 2.
- ListingService connected to actual Redis.
- First API request: HTTP 200, Cache MISS.
- Second API request: HTTP 200, Cache HIT.
- Redis key verified: RentIt:equipment-list.
- Azure and Durable Functions build successful.
- Listing, Booking and Deposit MVC integration verified.

### Pending
- Azure Functions runtime testing.
- Service Bus execution.
- Docker container execution.
- Azure deployment, ACR and APIM.
- Postman collection execution.

