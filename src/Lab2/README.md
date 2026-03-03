# Corporate Message Distribution System

## Overview

This project implements an object-oriented model of a corporate message
distribution system.\
The main goal of the work was not only to implement the required
functionality, but to deeply understand and apply:

-   **SOLID principles**
-   **GRASP principles**
-   **Structural design patterns**
-   **Mock-based unit testing using NSubstitute**

The solution was designed with extensibility, testability, and clean
architecture in mind.

------------------------------------------------------------------------

## Learning Outcomes

During the implementation of this project, I:

-   Gained practical experience applying **SOLID principles** in real
    architecture.
-   Applied **GRASP patterns** to properly distribute responsibilities.
-   Studied and implemented multiple **structural design patterns**.
-   Learned how to write **isolated unit tests using mocks** with
    **NSubstitute**.
-   Practiced designing loosely coupled integrations (archivers,
    notification systems).
-   Built a modular and extensible message delivery pipeline.

------------------------------------------------------------------------

## Architecture Overview

The system models a corporate messaging infrastructure with:

-   Messages (title, body, priority)
-   Users
-   Topics
-   Recipients
-   Archivers
-   Notification systems
-   Message formatters

The architecture is divided into clear modules:

    Archivers/
    MessageFormatters/
    Messages/
    NotificationSystems/
    Recipients/
    ResultTypes/
    Sinks/
    Topics/
    Users/
    ValueObjects/

This separation ensures strong cohesion and low coupling.

------------------------------------------------------------------------

## Applied SOLID Principles

### Single Responsibility Principle (SRP)

Each class has a single responsibility: - `User` manages user state and
message status - `Topic` distributes messages - `Archiver`
implementations handle message storage - `NotificationSystem`
implementations handle notifications

### Open/Closed Principle (OCP)

New: - Recipients - Archivers - Notification systems - Formatters\
can be added without modifying existing code.

### Liskov Substitution Principle (LSP)

All implementations of: - `IRecipient` - `IArchiver` -
`IMessageFormatter` - `INotificationSystem` - `ISink`

can be substituted transparently.

### Interface Segregation Principle (ISP)

Interfaces are small and focused: - `ISink` - `IRecipient` -
`IArchiver` - `INotificationSystem` - `IMessageFormatter`

### Dependency Inversion Principle (DIP)

High-level modules depend on abstractions: - `FormatterArchiver` depends
on `IMessageFormatter` - Formatters depend on `ISink` - Recipients
depend on abstractions instead of concrete implementations

------------------------------------------------------------------------

## Applied GRASP Principles

-   **Information Expert** -- `User` manages message status because it
    owns user messages.
-   **Creator** -- `Topic` creates message delivery flow.
-   **Low Coupling** -- External systems (archivers, notifications) are
    isolated.
-   **High Cohesion** -- Each module encapsulates a well-defined
    responsibility.
-   **Polymorphism** -- Used extensively for recipients, formatters, and
    archivers.

------------------------------------------------------------------------

## Implemented Structural Patterns

This project focuses heavily on structural design patterns.

### 1. Bridge

**Where:** `IMessageFormatter` + `ISink`

The formatting logic is separated from the output mechanism.

-   Abstraction: `IMessageFormatter`
-   Implementations: `MarkdownFormatter`
-   Implementors: `ISink`
    -   `ConsoleSink`
    -   `FileSink`

This allows combining any formatter with any output sink without
modifying code.

------------------------------------------------------------------------

### 2. Adapter

**Where:** Integration of external systems (notification systems, sinks)

The system adapts external behaviors (console output, sound
notification) to internal abstractions such as:

-   `INotificationSystem`
-   `ISink`

This allows external integrations without coupling delivery logic to
specific implementations.

------------------------------------------------------------------------

### 3. Decorator

**Where:** Recipient pipeline

Decorators extend recipient behavior dynamically:

-   `LoggingRecipient`
-   `ImportanceFilterRecipient`

These wrap `IRecipient` and enhance behavior without modifying core
logic.

This enables: - Logging - Priority filtering - Behavior composition

------------------------------------------------------------------------

### 4. Proxy

`LoggingRecipient` acts as a proxy by controlling access to the wrapped
recipient and adding behavior (logging) before delegating the call.

------------------------------------------------------------------------

### 5. Composite

**Where:** `GroupRecipient`

Allows treating: - A single recipient - A group of recipients

uniformly via `IRecipient`.

`GroupRecipient` forwards messages to all inner recipients.

------------------------------------------------------------------------

### 6. Facade

**Where:** `FormatterArchiver`

Provides a simplified interface for saving formatted messages while
hiding:

-   Formatting logic
-   Sink interaction
-   Archiving details

This reduces client-side complexity.

------------------------------------------------------------------------

## Message Delivery Pipeline

Message flow:

    Topic → Recipient → (Decorators) → endpoint:
        - User
        - Archiver
        - Notification system
        - Group

Decorators can be layered:

    LoggingRecipient(
        ImportanceFilterRecipient(
            UserRecipient(user)
        )
    )

This provides flexible and composable behavior.

------------------------------------------------------------------------

## Testability & Mocking

A major focus of the project was **testability**.

### Key Design Decisions

-   All integrations depend on interfaces.
-   No concrete dependency is hard-coded.
-   Console output is abstracted via `ISink`.
-   Notification systems are abstracted via `INotificationSystem`.
-   Archivers are abstracted via `IArchiver`.

### Mocking with NSubstitute

Using **NSubstitute**, I was able to:

-   Verify that logs are written
-   Verify filtering prevents message delivery
-   Verify archiver interactions
-   Count method calls
-   Test behavior without real console or file output

This ensures:

-   Isolation of units
-   Deterministic tests
-   No reliance on side effects

------------------------------------------------------------------------

## Key Functional Capabilities

-   Users track message status (read / unread)
-   Messages can only be marked as read once
-   Recipients can filter by priority
-   Recipients can log incoming messages
-   Messages can be archived in memory
-   Messages can be archived in formatted Markdown
-   Notification systems react to suspicious content
-   Group recipients distribute messages to multiple targets