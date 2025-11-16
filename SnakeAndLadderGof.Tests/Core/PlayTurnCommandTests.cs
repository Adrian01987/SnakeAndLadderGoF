using FluentAssertions;
using Moq;
using SnakeAndLadderGoF.Core.Commands;
using SnakeAndLadderGoF.Core.Factories;
using SnakeAndLadderGoF.Core.Models;
using SnakeAndLadderGoF.Core.States;

namespace SnakeAndLadderGof.Tests.Core;

public class PlayTurnCommandTests
{
    private readonly Player _player;
    private readonly Mock<IDie> _mockDie;
    private readonly Game _game;

    public PlayTurnCommandTests()
    {
        _player = new Player("Test", 'T');
        var board = new NormalGameBoardFactory().CreateBoard();
        _mockDie = new Mock<IDie>();
        _game = new Game(board, [_player], _mockDie.Object);
        _game.SetState(new InProgressState());
    }

    [Fact]
    public void Execute_ShouldMovePlayer_ByDieRollAmount()
    {
        // Arrange
        _player.Position = 10;
        _mockDie.Setup(d => d.Roll()).Returns(5);
        var command = new PlayTurnCommand(_game);

        // Act
        command.Execute();

        // Assert
        _player.Position.Should().Be(15);
    }

    [Fact]
    public void Execute_ShouldMovePlayerToLadderTop_WhenLandingOnLadderBottom()
    {
        // Arrange
        _player.Position = 1;
        _mockDie.Setup(d => d.Roll()).Returns(3); // Lands on ladder at 4
        var command = new PlayTurnCommand(_game);

        // Act
        command.Execute();

        // Assert
        _player.Position.Should().Be(14); // Top of the ladder
    }

    [Fact]
    public void Execute_ShouldMovePlayerToSnakeTail_WhenLandingOnSnakeHead()
    {
        // Arrange
        _player.Position = 12;
        _mockDie.Setup(d => d.Roll()).Returns(5); // Lands on snake at 17
        var command = new PlayTurnCommand(_game);

        // Act
        command.Execute();

        // Assert
        _player.Position.Should().Be(7); // Tail of the snake
    }

    [Fact]
    public void Execute_ShouldSetStateToGameOver_WhenPlayerWins()
    {
        // Arrange
        _player.Position = 97;
        _mockDie.Setup(d => d.Roll()).Returns(3); // Lands exactly on 100
        var command = new PlayTurnCommand(_game);

        // Act
        command.Execute();

        // Assert
        _game.IsOver.Should().BeTrue();
    }
}