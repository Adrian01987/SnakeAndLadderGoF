using FluentAssertions;
using SnakeAndLadderGoF.Core.Builders;

namespace SnakeAndLadderGof.Tests.Core;

public class GameBoardBuilderTests
{
    [Fact]
    public void WithSnake_ShouldThrowException_WhenHeadIsLowerThanTail()
    {
        // Arrange
        var builder = new GameBoardBuilder();

        // Act
        Action act = () => builder.WithSnake(10, 20);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Snake head must be greater than tail.");
    }

    [Fact]
    public void WithLadder_ShouldThrowException_WhenBottomIsHigherThanTop()
    {
        // Arrange
        var builder = new GameBoardBuilder();

        // Act
        Action act = () => builder.WithLadder(20, 10);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Ladder bottom must be less than top.");
    }

    [Fact]
    public void Build_ShouldThrowException_WhenSnakeAndLadderOverlap()
    {
        // Arrange
        var builder = new GameBoardBuilder()
            .WithSnake(20, 10);

        // Act
        Action act = () => builder.WithLadder(20, 30);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot place Ladder bottom at position 20. It is already a snake head.");
    }

    [Fact]
    public void Build_ShouldThrowException_WhenPlacingOnFinalSquare()
    {
        // Arrange
        var builder = new GameBoardBuilder().WithBoardSize(100);

        // Act
        Action act = () => builder.WithSnake(100, 50);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot place Snake head at the final square (position 100).");
    }
}