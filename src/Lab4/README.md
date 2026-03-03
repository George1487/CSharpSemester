# File System Interaction and Management Application

## Overview

This project is a console application for interacting with and managing a file system through UNIX-like commands (paths support absolute/relative formats, `.` and `..`).  
The main goal of this laboratory work was to demonstrate solid understanding of:

- **SOLID principles**
- **Behavioral design patterns** (State, Strategy, Template Method, Visitor)
- **Structural and creational patterns where appropriate**
- Clean separation between **command parsing**, **business logic**, **file system integration**, and **output**

The solution is implemented without third‑party libraries and is designed to be extensible and testable.

---

## Learning Outcomes

During the implementation of this project, I:

- Practiced building a layered console application without coupling core logic to the console UI
- Applied SOLID to keep modules small, cohesive, and replaceable
- Studied and implemented key **behavioral patterns** used in real CLI architectures:
    - **State**
    - **Strategy**
    - **Template Method**
    - **Visitor**
- Designed a command parser that can be extended while following **OCP**
- Implemented lazy tree traversal (no full FS snapshot kept in memory)

---

## Project Structure

The solution is split into two projects:

- **Lab4.Core** — domain logic, parsing, commands, abstractions
- **Lab4.Presentation** — console entry point

Core modules:

```
Commands/
Contexts/
FileSystems/
OutPutters/
Parsers/
TreeNodes/
ValueObjects/
```

---

## Behavioral Patterns (Main Focus)

### 1) State

**Goal:** Make application behavior depend on whether a file system is connected.

**Where:** `Contexts/FileSystemContext.cs`  
`FileSystemContext` stores connection state (`IsConnected`, `RootPath`, `CurrentPath`, `FileSystem`) and changes behavior based on it.

- `connect` switches the context into the “connected” state
- `disconnect` returns the context to the “not connected” state
- Commands validate `IsConnected` before executing FS operations (e.g., `TreeListCommand`, `ConsoleFileShowCommand`)

This keeps the “connected / disconnected” rules centralized and consistent.

---

### 2) Strategy

**Goal:** Make the system pluggable and able to switch implementations without rewriting business logic.

**Where (File System Strategy):** `FileSystems/IFileSystem.cs` + `FileSystems/LocalFileSystem.cs`  
All operations depend on `IFileSystem`, so adding another FS type (e.g., remote, virtual, archive) can be done by implementing the interface and selecting it in the `connect` command logic.

**Where (Output Strategy):** `OutPutters/IOutPutter.cs` + `OutPutters/ConsoleOutPutter.cs`  
Commands write output through `IOutPutter`, so output can be redirected (file, buffer, tests) without changing command logic.

---

### 3) Template Method

**Goal:** Define the skeleton of parsing/handling while allowing steps to be customized by subclasses.

**Where:** `Parsers/Handlers/AbstractHandler.cs`  
`AbstractHandler` provides a base `Handle(...)` behavior and defines the common “pass to next handler if not matched” flow.  
Concrete handlers override `Handle(...)` to implement command-specific parsing, and fall back to `base.Handle(tokens)` when the pattern does not match.

This creates a consistent parsing algorithm across all handlers and avoids duplication.

---

### 4) Visitor

**Goal:** Separate algorithms (printing) from the file system tree node objects.

**Where:** `TreeNodes/INodeVisitor.cs`, `TreeNodes/TreePrintVisiter.cs`, `TreeNodes/DirectoryNode.cs`, `TreeNodes/FileNode.cs`

The file tree is represented as nodes (`INode`):
- `DirectoryNode`
- `FileNode`

Printing is implemented as a **Visitor** (`TreePrintVisiter`) which knows how to render each node type, including configurable tree formatting, indentation, and symbols.

This keeps node classes clean and makes it easy to add new operations (e.g., export, stats, filtering) without modifying node classes.

---

## Command Parsing Architecture

### Chain of Responsibility (Parser Pipeline)

Although the lab focuses on the behavioral patterns above, the parsing system is also built as a classic handler chain:

- `Parsers/Handlers/*CommandHandler.cs`
- `Parsers/ChainsFactories/DefaultChainFactory.cs`
- `Parsers/Handlers/AbstractHandler.cs`

Each handler tries to parse tokens into a specific command; if it cannot, it delegates to the next handler.  
This design supports OCP for adding new commands and new flags.

### Iterator for Tokens

Token traversal is encapsulated into `TokenIterator` (`Parsers/Handlers/Iterators/TokenIterator.cs`), which keeps parsing code readable and consistent across handlers.

---

## Command Execution Layer

Each command implements:

- `Commands/ICommand.cs`

Examples:
- `LocalConnectCommand`, `DisconnectCommand`
- `TreeGotoCommand`, `TreeListCommand`
- `ConsoleFileShowCommand`
- `FileMoveCommand`, `FileCopyCommand`, `FileDeleteCommand`, `FileRenameCommand`

Commands depend only on abstractions (`IFileSystemContext`, `IFileSystem`, `IOutPutter`) which makes behavior testable and keeps UI separate.

---

## Path Management

Path resolution rules (absolute/relative, `.` and `..`, staying inside root connection path) are isolated in:

- `Contexts/IPathManager.cs`
- `Contexts/PathManager.cs`

`FileSystemContext.MakePath(...)` delegates to `PathManager`, so all commands share the same path rules.

---

## Test Coverage

The primary required scenario is covered:

- **Command parser tests**: validating that console input tokens produce the correct command type with correct arguments.

Because output and file system access are abstracted (`IOutPutter`, `IFileSystem`), the parser and command layer can be tested in isolation (including with mocks/stubs).