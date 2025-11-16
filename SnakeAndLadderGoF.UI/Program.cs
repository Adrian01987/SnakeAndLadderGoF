using SnakeAndLadderGoF.Core.Models;
using SnakeAndLadderGoF.Core.States;
using SnakeAndLadderGoF.UI;

// 0. Setup dependencies
var console = new SystemConsole();
var playerSetup = new PlayerSetup(console);

// 1. Create players
var players = playerSetup.CreatePlayers();

// 2. Select game mode and create the board factory
var boardFactory = playerSetup.SelectGameModeFactory();
var board = boardFactory.CreateBoard();

// 3. Create the main Game object (our "Subject").
var game = new Game(board, players, new Die());

// 4. Create the ConsoleView (our "Observer").
// The view automatically subscribes to the game's events in its constructor.
var _ = new ConsoleView(game, console);

// 5. Start the game.
// This triggers the ReadyToStartState, which fires the first event.
game.Start();

// 6. Main game loop.
// The loop continues until the game's state is GameOverState.
// The pause between turns is handled by Console.ReadLine() inside the ConsoleView observer.
while (!game.IsOver)
{
    // Each call executes the next turn, which is managed by the current state object.
    // The state change triggers events that the view listens to.
    game.PlayTurn();
}
