# Snakes and Ladders: A Study in Software Design Patterns

This project implements the classic game of Snakes and Ladders, but with a strong emphasis on software architecture and the synergistic use of design patterns. It serves as a practical example of how to apply Gang of Four (GoF) patterns and SOLID principles to build a system that is robust, extensible, and highly testable.

This project was developed with the assistance of an AI assistant to accelerate development and explore modern coding practices.

## Educational Goals

The primary purpose of this repository is not just to create a playable game, but to showcase and document the application of key software engineering concepts. It is intended for developers who want to see a practical implementation of:

-   **Clean Architecture:** Separating concerns into distinct, independent layers.
-   **SOLID Principles:** Building a foundation for maintainable and scalable software.
-   **GoF Design Patterns:** Using a suite of proven solutions for common software design problems.
-   **Dependency Injection & Testability:** Ensuring code quality and reliability by designing for comprehensive testing.

## Architectural Overview

The solution follows the principles of **Clean Architecture**, dividing the codebase into three main projects:

-   `SnakeAndLadderGoF.Core`: Contains the core business logic, domain models, and abstractions (interfaces). It has no dependencies on any specific UI or framework.
-   `SnakeAndLadderGoF.UI`: A console-based user interface that depends on the Core project. It is responsible for all user interactions and rendering the game state.
-   `SnakeAndLadderGof.Tests`: Contains unit and integration tests for the Core project, ensuring the logic is correct and reliable.

This separation ensures that the core game logic is independent of its presentation, making it easy to swap the console UI for a web or desktop UI in the future.

## Design Patterns Implemented

This project leverages a rich combination of GoF design patterns to manage complexity, promote loose coupling, and enhance flexibility.

### Class Diagram Overview

The following diagram illustrates the relationships between the key components and the patterns they implement.

```mermaid
classDiagram
    direction LR

    class Program {
        +main()
    }

    class PlayerSetup {
        +CreatePlayers() List~Player~
        +SelectGameModeFactory() IGameBoardFactory
    }
    Program --> PlayerSetup

    class Game {
        +PlayTurn()
        +Start()
        +IsOver
        +GameEvent
    }
    Program --> Game

    class ConsoleView {
        +OnGameUpdated()
    }
    Program --> ConsoleView
    ConsoleView ..> Game : Observes

    class IConsole {
        <<interface>>
    }
    PlayerSetup --o IConsole
    ConsoleView --o IConsole

    class IGameBoardFactory {
        <<interface>>
        +CreateBoard() GameBoard
    }
    PlayerSetup ..> IGameBoardFactory
    class NormalGameBoardFactory
    class ChaoticGameBoardFactory
    class ExtremeGameBoardFactory
    IGameBoardFactory <|-- NormalGameBoardFactory
    NormalGameBoardFactory <|-- ChaoticGameBoardFactory
    ChaoticGameBoardFactory <|-- ExtremeGameBoardFactory

    class GameBoardBuilder {
        +WithSnake()
        +WithLadder()
        +Build() GameBoard
    }
    NormalGameBoardFactory ..> GameBoardBuilder

    class GameBoard
    IGameBoardFactory ..> GameBoard

    class IGameState {
        <<interface>>
        +PlayTurn(Game)
    }
    Game o-- IGameState
    class InProgressState
    class ReadyToStartState
    class GameOverState
    IGameState <|-- InProgressState
    IGameState <|-- ReadyToStartState
    IGameState <|-- GameOverState

    class PlayTurnCommand {
        +Execute()
    }
    InProgressState ..> PlayTurnCommand

    class ISquare {
        <<interface>>
        +LandOn(Player)
    }
    GameBoard o-- "1..*" ISquare
    class SquareDecorator {
        <<abstract>>
    }
    class NormalSquare
    class SnakeSquare
    class LadderSquare
    ISquare <|-- NormalSquare
    ISquare <|-- SquareDecorator
    SquareDecorator <|-- SnakeSquare
    SquareDecorator <|-- LadderSquare
    SquareDecorator o-- ISquare : wraps
```

### Pattern Descriptions

1.  **Abstract Factory:** The `IGameBoardFactory` interface and its concrete implementations (`NormalGameBoardFactory`, `ChaoticGameBoardFactory`, `ExtremeGameBoardFactory`) provide a way to create families of related objects without specifying their concrete classes. This allows the client to select a "game mode" and receive a fully configured game board without knowing the details of its construction.

2.  **Builder:** The `GameBoardBuilder` is used to construct the complex `GameBoard` object. Its fluent interface provides a clear and readable API for setting the board size and adding snakes and ladders, while also encapsulating the validation logic to ensure a valid board is created.

3.  **State:** The `IGameState` interface and its implementations (`ReadyToStartState`, `InProgressState`, `GameOverState`) allow the `Game` object to alter its behavior when its internal state changes. This pattern cleanly separates the logic for different phases of the game.

4.  **Observer:** The `Game` class acts as the `Subject`, notifying observers when a game event occurs. The `ConsoleView` is an `Observer` that subscribes to these events to update the UI. This decouples the game's core logic from its presentation.

5.  **Command:** The `PlayTurnCommand` encapsulates a request to execute a player's turn as a single object. This isolates the complex turn logic from the `InProgressState`, making the state machine simpler and the turn logic easier to manage and test.

6.  **Decorator:** The `SquareDecorator` abstract class and its concrete children (`SnakeSquare`, `LadderSquare`) add new responsibilities to `ISquare` objects dynamically. This allows us to "wrap" a `NormalSquare` with snake or ladder functionality without modifying the base class.

7.  **Factory Method (Simple Factory):** The static `SquareFactory` centralizes the creation of `ISquare` objects. It decides whether to return a `NormalSquare` or wrap it in one of the decorators, hiding this instantiation logic from the `GameBoardBuilder`.

## How to Run the Project

1.  Clone the repository.
2.  Open the solution in Visual Studio 2022 or your preferred .NET IDE.
3.  Set `SnakeAndLadderGoF.UI` as the startup project.
4.  Run the application (e.g., by pressing `Ctrl+F5`).

You can also run the application from the command line:

```
# Navigate to the UI project directory
cd SnakeAndLadderGoF.UI

# Run the application
dotnet run
```
