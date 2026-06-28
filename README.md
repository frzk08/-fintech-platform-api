# Fintech Platform API

A production-grade REST API demonstrating Clean Architecture, CQRS, and MediatR patterns in .NET 10 — built to reflect real-world institutional fintech platform engineering.

## Architecture Overview

    src/
    FintechPlatform.Domain       — Core business entities, no external dependencies
    FintechPlatform.Application  — CQRS commands, queries, handlers, interfaces
    FintechPlatform.Infrastructure — Repository implementations
    FintechPlatform.API          — Controllers, DI registration, middleware

## Dependency Flow

    API → Application → Domain
    Infrastructure → Application

## Patterns Demonstrated

- Clean Architecture — 4-layer separation with enforced dependency direction
- CQRS — Commands and Queries separated under Application layer
- MediatR — Decoupled request handling via mediator pipeline
- Repository Pattern — ITradeOrderRepository abstraction over data store
- Domain Entities — Encapsulated state with private setters and factory methods

## Trade Order Lifecycle

    Pending → Confirmed → Settled
    Pending → Rejected

## Endpoints

- POST /api/tradeorders — Submit a new FX trade order
- GET  /api/tradeorders/{id} — Retrieve trade order by ID

## Sample Request

    POST /api/tradeorders
    {
      "symbol": "EUR/USD",
      "quantity": 100000,
      "price": 1.0823
    }

## Tech Stack

- .NET 10 / C# 13
- MediatR 14
- FluentValidation
- Swashbuckle (Swagger)
- MongoDB.Driver (ready for persistence layer)

## Running Locally

    dotnet restore
    dotnet build
    dotnet run --project src/FintechPlatform.API

Open Swagger UI at http://localhost:5294/swagger

## Roadmap

- MongoDB persistence replacing in-memory repository
- Outbox Pattern for reliable event publishing
- Azure Service Bus integration
- FluentValidation pipeline behaviour
- Unit tests with xUnit and Moq
- Docker containerisation
- Terraform IaC for Azure AKS deployment

## Author

Fraaz Khan — Lead Engineer and Engineering Manager at StoneX Group Inc.
18+ years building high-availability backend platforms in fintech and enterprise environments.
LinkedIn: https://linkedin.com/in/fraazkhan-frzk
GitHub: https://github.com/frzk08