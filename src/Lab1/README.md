# 🚄 Magnetic Levitation Train Route Simulator

Educational project implemented in C# as part of an OOP laboratory assignment.

The simulator models an automated magnetic levitation train system and determines whether a train successfully completes a route, as well as the total time required to pass it.

---

## 🎯 Project Goal

To design and implement an object-oriented simulation of train movement across different types of route sections while respecting physical constraints and business rules.

---

## 🧠 Key OOP Experience Gained

This project was focused on practicing and applying core Object-Oriented Programming principles in C#.

### 🔹 1. Composition (Aggregation & Association)

- **Aggregation**  
  `Route` aggregates an immutable collection of route sections.  
  The route coordinates their execution but does not tightly couple their internal logic.

- **Association**  
  Route sections interact with the `Train` entity through well-defined interfaces, without owning or controlling its lifecycle.

This helped me better understand how to properly structure object relationships and separate responsibilities.

---

### 🔹 2. Polymorphism

All route sections implement a common interface:

- Regular magnetic path
- Force magnetic path
- Station

The `Route` works with them through abstraction, allowing behavior to vary depending on section type without conditional logic.

This reinforced my understanding of interface-based design and extensibility.

---

### 🔹 3. Result Type for Error Handling

Business failures are handled using **Result types** instead of exceptions.

Examples of failure cases:
- Exceeding maximum force
- Exceeding speed limits
- Invalid physical states (zero or negative speed)

This approach:
- Makes error states explicit
- Improves readability
- Avoids exception-driven business logic
- Encourages functional-style flow control

---

### 🔹 4. Value Objects (VO)

The project actively uses immutable **Value Objects** to encapsulate domain data such as:

- Distance
- Time
- Speed
- Force
- Accuracy
- Weight

Benefits:
- Eliminates primitive obsession
- Ensures immutability
- Validates constraints at creation
- Improves domain clarity

This significantly strengthened my understanding of domain modeling and data abstraction.

---

## 🏗 Architecture Overview

- `Train` — encapsulates physics logic (speed, acceleration, force application)
- `Route` — coordinates execution of sections
- `ISection` — polymorphic contract for route parts
- Result types — explicit success/failure modeling
- Value Objects — immutable domain primitives

---

## 🧪 Testing

All required business scenarios are covered with unit tests, including:

- Successful route completion
- Speed limit violations
- Force limit violations
- Station handling logic
- Complex acceleration/deceleration cases

---