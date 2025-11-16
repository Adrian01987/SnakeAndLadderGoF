using FluentAssertions;
using Moq;
using SnakeAndLadderGoF.Core.Factories;
using SnakeAndLadderGoF.Core.Models;
using SnakeAndLadderGoF.Core.States;

namespace SnakeAndLadderGof.Tests;

public class GameIntegrationTests
{
    [Fact]
    public void FullGame_ShouldTransitionStatesAndDeclareWinner()
    {
        // Arrange
        var player1 = new Player("P1", 'A');
        var player2 = new Player("P2", 'B');
        var board = new NormalGameBoardFactory().CreateBoard();
        var mockDie = new Mock<IDie>();

        // Rig the die rolls for a predictable, short game
        mockDie.SetupSequence(d => d.Roll())
            .Returns(3)      // P1 moves to 3.
            .Returns(4)      // P2 moves to 4, climbs ladder to 14.
            .Returns(3)      // P1 moves to 6.
            .Returns(3)      // P2 moves to 17, slides down snake to 7.
            .Returns(90)     // P1 moves to 96.
            .Returns(1)      // P2 moves to 8.
            .Returns(4);     // P1 moves to 100 and wins.

        var game = new Game(board, [player1, player2], mockDie.Object);

        // Act
        game.Start(); // Transitions to InProgressState
        while (!game.IsOver)
        {
            game.PlayTurn();
        }

        // Assert
        game.IsOver.Should().BeTrue();
        player1.Position.Should().Be(100);
        player2.Position.Should().Be(8);
    }
}