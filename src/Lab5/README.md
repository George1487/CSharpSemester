# ATM System

## Overview

This project implements an **ATM (Automated Teller Machine) system** with an **ASP.NET Web API** presentation layer and a **hexagonal (ports & adapters) architecture**.

The main focus of this laboratory work was:

- Designing a **multi-layer solution** that follows **hexagonal architecture**
- Learning and applying **Microsoft.Extensions.DependencyInjection (MSDI)** for wiring abstractions to implementations
- Keeping the **business logic independent** from both storage (repositories) and the Web layer
- Ensuring the system is easy to extend and test via clean abstractions

---

## Key Concepts Practiced

### Hexagonal Architecture (Ports & Adapters)

The solution is organized around the idea that:

- The **core** contains domain logic and use-cases
- The core depends only on **ports (interfaces / contracts)**
- External concerns (storage, Web API) are implemented as **adapters** plugged into the ports

In this project, the ports & adapters approach is visible in the separation of modules:

- **Inbound** — input ports (use-case contracts / DTOs)
- **Core** — use-cases and domain model
- **Outbound** — output ports (repository contracts, external service contracts)
- **Infrastructure** — adapters (in-memory repositories, password manager)
- **Presentation.Http + Web** — inbound adapter (ASP.NET controllers + startup)

---

## Project Structure

```
Core/                -> domain + services (use cases)
Inbound/             -> input ports (use-case service contracts)
Outbound/            -> output ports (repositories + external contracts)
Infrastructure/       -> adapters (in-memory repos, system password manager)
Presentation.Http/    -> ASP.NET controllers (presentation adapter)
Web/                  -> application entry point (Program.cs)
```

---

## MSDI (Microsoft.Extensions.DependencyInjection)

A key requirement of this lab was wiring dependencies using **MSDI** and encapsulating registrations within each module.

This project follows that requirement by providing **extension methods** per module:

- `Core/ServiceCollectionExtensions.cs` — registers core services and binds ports to implementations
- `Infrastructure/ServiceCollectionExtensions.cs` — registers repository implementations and infrastructure adapters
- `Presentation.Http/ServiceCollectionExtension.cs` — registers ASP.NET controllers

The application composition root is in `Web/Program.cs`, where modules are combined:

```csharp
builder.Services.AddPresentationHttp();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCore();
```

This keeps dependency wiring centralized and avoids hard dependencies between modules.

---

## Core Business Capabilities

The ATM system supports:

- Creating sessions (user / admin)
- Creating a bill (account)
- Viewing bill balance
- Withdrawing money
- Replenishing bill balance
- Viewing operation history

All account operations create an operation history entry.

---

## Sessions

Session creation returns a **session key (Guid)**, and further operations require the session id for authorization.

Implemented session endpoints (controllers):

- `POST /api/session/user` — user session (bill number + pin)
- `POST /api/session/admin` — admin session (system password)

Session data is stored via a repository abstraction (`ISessionRepository`) and implemented as an in-memory adapter in Infrastructure.

---

## Web API Layer

The Web API is implemented using **ASP.NET controllers** (Minimal API is not used).

Main controllers:

- `Presentation.Http/Controllers/SessionController.cs`
- `Presentation.Http/Controllers/BillsController.cs`

Example bill endpoints:

- `POST /api/bill/create`
- `GET  /api/bill/balance?sessionId=...`
- `POST /api/bill/replenish`
- `POST /api/bill/withdraw`
- `GET  /api/bill/history?sessionId=...`

For incorrect operations the controller returns basic HTTP errors:
- `Unauthorized` for authorization failures
- `BadRequest` for validation / domain errors

---

## Storage / Infrastructure

The project uses **in-memory repositories**, but the core does **not** depend on how data is stored.

Outbound ports (contracts):

- `IBillRepository`
- `IOperationsRepository`
- `ISessionRepository`

Infrastructure adapters:

- `InMemoryBillRepository`
- `InMemoryOperationsRepository`
- `InMemorySessionRepository`

System password is parameterized via configuration and provided through:

- `ISystemPasswordManager`
- `SystemPasswordManager`

Default value is `"admin"` if configuration is missing.

---

## Testability

Even though storage is implemented in-memory, the architecture is designed so that **business logic can be tested in isolation**:

- Core services depend on repository **interfaces**, not concrete classes
- Repository implementations can be replaced with **mock types** (e.g., NSubstitute) in unit tests
- Tests can focus strictly on business rules (withdrawal / replenishment) without any dependency on Web API or storage internals

---

## How to Run

1. Open the solution folder and build the `Web` project.
2. Run the `Web` project.
3. Use the available controller endpoints under `/api/session/*` and `/api/bill/*`.

System password can be configured in `Web/appsettings.json` via the `SystemPassword` key.