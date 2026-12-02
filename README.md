# RentIt - Equipment Rental Marketplace

## Overview
RentIt is an equipment rental application developed using
ASP.NET Core MVC and a microservices architecture.

## Technologies
- .NET 10 and ASP.NET Core MVC
- ASP.NET Core Web API
- SQL Server and Entity Framework Core
- Ocelot API Gateway
- JWT Authentication
- Redis Distributed Cache
- Azure Service Bus Emulator
- Azure Functions and Durable Functions
- Docker and Docker Compose
- GitHub Actions
- GitHub Copilot and Model Context Protocol (MCP)
- Postman and Newman
- xUnit

## Architecture

```mermaid
flowchart TD
    User --> MVC
    MVC --> MainDB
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
    Copilot --> MCP
    MCP --> Gateway
    MCP --> Documentation
    MVC -.-> KeyVault
    MVC -.-> AppConfiguration
    Timer --> DurableFunctions
```

Key Vault and Azure App Configuration connections are
configured but cloud integration has not been verified.

## Milestone 1 - Monolithic Application

- ASP.NET Core MVC application
- SQL Server database integration
- Equipment and category management
- User authentication and authorization
- Repository and service layers
- Dependency injection
- SOLID principles
- Unit testing

## Milestone 2 - Microservices and Cloud

### Microservices
- ListingService manages equipment listings.
- BookingService manages rental bookings.
- DepositService manages deposit records.
- Each service uses a separate SQL Server database.
- Ocelot routes requests to the microservices.
- MVC provides read-only integration with all three services.

### Security
- JWT authentication
- Admin, Owner and Renter roles
- Role-based authorization
- Input validation
- Secure HTTP response headers

### Service Bus
- Azure Service Bus Emulator runs locally using Docker.
- BookingService publishes BookingCreated events.
- DepositService receives booking events.
- Event publishing and receiving verified locally.

### Redis
- Redis installed using Ubuntu WSL 2.
- Distributed caching implemented in ListingService.
- Cache MISS and Cache HIT verified.
- Cache key: RentIt:equipment-list.
- Docker Redis connectivity verified.

### Azure Functions
- Timer-triggered BookingReminder function.
- Durable RentalWorkflow orchestration.
- CheckRentalStatus and PrepareReminder activities.
- Local execution verified using Azure Functions Core Tools
  and Azurite.
- Reminder activities demonstrate workflow execution.

### Docker
- Dockerfiles implemented for all three microservices
  and the API Gateway.
- Docker images built and containers executed locally.
- Docker Compose manages microservices, gateway and Redis.
- All three Docker gateway GET endpoints returned HTTP 200.
- Redis connectivity returned PONG.

### Postman and Newman
- Original Postman API collection included.
- RentIt.SafeCrud.postman_collection.json contains
  automated CRUD tests using dynamically generated IDs.
- JWT login and CRUD requests executed successfully.

Results:
- Requests executed: 16
- Assertions passed: 15
- Failed assertions: 0
- Execution time: 7.1 seconds

CRUD tests verify HTTP response status codes.

## Milestone 3 - DevOps and Automated Deployment

- GitHub repository and feature branches.
- Pull request based development workflow.
- GitHub Actions continuous integration.
- Automated project builds and unit testing.
- MVC build artifact generation.
- Azure Functions included in CI build configuration.
- Azure App Service CD workflow configuration.
- Azure Key Vault configuration support.
- Azure App Configuration support.

### Feature Flag
MicroservicesDashboard is controlled through appsettings.json.

- true: Dashboard enabled.
- false: Dashboard disabled.

Both conditions were verified locally without restarting
the application.

## Milestone 4 - AI Integration

### GitHub Copilot
- Code generation and refactoring
- Unit test generation
- Dependency vulnerability analysis
- Technical documentation

### MCP Integration
- Equipment listing retrieval tool.
- Booking retrieval tool.
- Documentation search tool.
- JWT-protected API integration.
- Equipment and booking retrieval verified using Copilot.

### Local RAG
- Keyword-based retrieval from README documentation.
- MCP documentation search retrieves relevant context.
- GitHub Copilot generates grounded answers.
- Local retrieval and answer generation tested.

### Responsible AI
See docs/ResponsibleAI.md.

## Local Execution

Prerequisites:
- .NET 10 SDK
- SQL Server
- Docker Desktop
- Redis
- Azure Functions Core Tools
- Azurite
- Node.js and Newman

Configure SQL Server databases, matching JWT user secrets
and local service connection settings before execution.

Run each application in a separate terminal:

    dotnet run --project RentIt.csproj --urls http://127.0.0.1:5256
    dotnet run --project ListingService --urls http://localhost:5195
    dotnet run --project BookingService --urls http://127.0.0.1:5274
    dotnet run --project DepositService --urls http://127.0.0.1:5027
    dotnet run --project RentItGateway --urls http://localhost:5236

Start Redis and the Service Bus Emulator before testing
their respective integrations.

Docker Compose requires database connection strings
and JWT settings supplied through environment variables.

## Application URLs

| Application | URL |
|---|---|
| MVC | http://127.0.0.1:5256 |
| Microservices Dashboard | http://127.0.0.1:5256/Microservices |
| API Gateway | http://localhost:5236 |
| Swagger | http://localhost:5236/swagger |
| Docker API Gateway | http://127.0.0.1:6236 |

## Security Remediation

GitHub Copilot assisted in identifying vulnerable
transitive dependencies.

| Package | Previous Version | Updated Version |
|---|---|---|
| NuGet.Packaging | 6.12.1 | 6.12.5 |
| NuGet.Protocol | 6.12.1 | 6.12.5 |
| System.Security.Cryptography.Pkcs | 9.0.x | 10.0.13 |

All eight projects were scanned after the updates.
No known vulnerable packages were reported by the
current NuGet sources.

## Testing Results

| Test | Result |
|---|---|
| Release project builds | 8/8 successful |
| xUnit tests | 12/12 passed |
| Newman CRUD requests | 16 executed |
| Newman assertions | 15/15 passed |
| Redis Cache HIT and MISS | Verified |
| Service Bus event transfer | Verified locally |
| Azure Functions runtime | Verified locally |
| Durable Functions runtime | Verified locally |
| Feature flag ON/OFF | Verified |
| Docker images | 4 built |
| Updated Docker GET APIs | 3/3 HTTP 200 |
| NuGet vulnerability scan | 8/8 projects passed |

## Current Limitations

- Azure Container Registry integration is pending.
- Azure cloud deployment is pending.
- Azure API Management publishing is pending.
- Azure Key Vault and managed identity runtime verification
  are pending.
- Cloud-based Azure App Configuration verification is pending.
- End-to-end cloud CD execution is pending.
- Microsoft Foundry agent deployment is pending.
- Service Bus and Functions were verified locally.
- MVC microservices integration is read-only.
- Reminder activities demonstrate workflow execution rather
  than production notification delivery.
- Full cross-service rental lifecycle testing is pending.
- Three existing MVC compiler warnings remain.
- Updated host application runtime verification is pending.

Cloud deployment remains pending because an active
Azure subscription is unavailable.

