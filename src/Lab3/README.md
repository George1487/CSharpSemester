# Combat Simulator Model

## Overview

This project implements the logical core of a fantasy battle simulator.\
The focus of this laboratory work was to design a flexible and
extensible combat system using:

-   **Core OOP principles**
-   **SOLID principles**
-   **Structural design patterns**
-   **Creational design patterns (Builder, Abstract Factory,
    Prototype)**

The solution models configurable fantasy entities, combat mechanics,
modifiers, spells, and battle resolution logic.\
Special attention was given to correct object lifecycle management and
isolation between different contexts (catalog, player table, battle).

------------------------------------------------------------------------

## Learning Outcomes

During the implementation of this project, I:

-   Strengthened my understanding of **SOLID principles in complex
    domain modeling**
-   Applied structural patterns in combination with creational patterns
-   Deeply explored **Builder pattern (multiple variations)**
-   Implemented **Abstract Factory** for entity creation
-   Applied **Prototype pattern** for safe entity cloning
-   Designed extensible combat mechanics
-   Built modular and testable architecture
-   Covered the solution with unit and functional tests

------------------------------------------------------------------------

## Architecture Overview

The system models:

-   Fantasy entities (creatures)
-   Modifiers affecting combat behavior
-   Spells permanently enhancing creatures on player tables
-   Player tables
-   Battle orchestration
-   Entity catalog
-   Factories and builders for configuration

Project structure:

    Battles/
    Builders/
    Catalogs/
    Entities/
    Factories/
    Modifiers/
    PlayersTables/
    ResultTypes/
    Spells/
    ValueObjects/

The architecture ensures separation between:

1.  Creatures in catalog
2.  Creatures on player tables
3.  Creatures during battle

State mutations during battle do not affect catalog or other players.

------------------------------------------------------------------------

## Applied SOLID Principles

### Single Responsibility Principle

-   `Battle` handles combat orchestration only.
-   `PlayersTable` manages table-specific logic.
-   Factories handle entity creation.
-   Builders configure entities.
-   Modifiers encapsulate combat behavior extensions.

### Open/Closed Principle

-   New entities can be added via new factories/builders.
-   New modifiers can be introduced without modifying existing entities.
-   New spells can be implemented independently.

### Liskov Substitution Principle

All entities implement `IEntity`, ensuring polymorphic behavior during
battle.

### Interface Segregation Principle

Small focused abstractions: - `IEntity` - `ISpell` - `IBuilder` -
`IFactoryEntities` - `IFactoryBuilders`

### Dependency Inversion Principle

High-level modules (`Battle`, tables) depend only on abstractions.

------------------------------------------------------------------------

## Creational Patterns Used

This project focuses heavily on **creational design patterns**.

### 1. Builder (Multiple Variations)

**Where:** `Builders/`

-   `EntityBuilder`
-   `IBuilder`

Builders encapsulate configuration of entities: - Base stats -
Modifiers - Custom configuration

This allows: - Flexible configuration - Step-by-step construction -
Post-configuration adjustments

Configuration logic is separated from entity logic.

------------------------------------------------------------------------

### 2. Abstract Factory

**Where:** `Factories/`

Each concrete entity type has: - Entity factory (`IFactoryEntities`) -
Builder factory (`IFactoryBuilders`)

Examples: - `CombatAnalystFactory` - `AngryWarriorFactory` -
`MimicChestFactory` - `ImmortalHorrorFactory` - `AmuletsMasterFactory`

Factories provide unified abstraction for creating different types of
entities without exposing concrete implementations.

------------------------------------------------------------------------

### 3. Prototype

The system uses cloning to separate:

-   Catalog entities
-   Player table entities
-   Battle entities

When a creature is added to a table or battle, a copy is created.\
This ensures:

-   Mutations in battle do not affect catalog
-   Player table changes do not affect other players
-   Safe state isolation

------------------------------------------------------------------------

## Structural Patterns Used

### Decorator-like Behavior via Modifiers

Modifiers dynamically extend entity behavior:

-   `MagicShield`
-   `AttackSkill`

Multiple modifiers can be applied and combined.\
Entities themselves are unaware of modifier internals.

------------------------------------------------------------------------

### Composition for Behavior Aggregation

Entities aggregate modifiers without knowing implementation details,
allowing behavior extension without violating OCP.

------------------------------------------------------------------------

## Combat System

### Battle

`Battle` orchestrates fight logic between two player tables.

Rules implemented:

-   Players attack alternately
-   Only alive entities (health \> 0) can attack or be attacked
-   Only entities with positive attack can attack
-   Victory conditions:
    -   One player has attackers, opponent has no targets → victory
    -   Neither can attack → draw

Battle modifications are temporary and isolated.

------------------------------------------------------------------------

## Entity Context Separation

### 1. Catalog Entities

Templates used to create new instances.

### 2. Player Table Entities

Can receive permanent spell effects. Changes do not affect catalog or
other players.

### 3. Battle Entities

Temporary state during combat. All temporary stat changes are discarded
after battle.

This separation is achieved via Prototype-based cloning.

------------------------------------------------------------------------

## Modifiers

Modifiers alter attack or damage behavior.

Implemented modifiers:

-   **Magic Shield** -- blocks first incoming damage.
-   **Attack Skill** -- allows second attack if creature survives first.

Key properties:

-   Multiple modifiers can stack.
-   Effects combine correctly.
-   Entities do not depend on modifier implementations.
-   Modifiers do not require separate abstraction hierarchy.

Factories: - `ShieldFactory` - `AtackSkillFactory`

------------------------------------------------------------------------

## Spells

Spells permanently enhance creatures on player tables.

Implemented spells:

-   `StrengthPotion` (+5 attack)
-   `StaminaPotion` (+5 health)
-   `DefendAmulet` (adds Magic Shield)
-   `MagicMirror` (swaps attack and health)

Spells follow OCP and can be extended independently.

------------------------------------------------------------------------

## Concrete Entities

Implemented fantasy creatures:

-   **Combat Analyst** -- increases attack before attacking (battle-only
    effect).
-   **Angry Warrior** -- doubles attack when receiving non-lethal
    damage.
-   **Mimic Chest** -- copies maximum stats before attack.
-   **Immortal Horror** -- resurrects once per battle with 1 HP.
-   **Amulets Master** -- starts with Magic Shield and Attack Skill.

Each entity encapsulates its own battle behavior without coupling to
modifiers.

------------------------------------------------------------------------

## Test Coverage

The project is covered with:

-   Unit tests for individual modules
-   Functional tests for battle scenarios

Testing validates:

-   Correct battle resolution
-   Modifier stacking behavior
-   Spell effects
-   Resurrection logic
-   Double attack behavior
-   State isolation between catalog, table, and battle
