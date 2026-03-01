using CSharpSemester.Lab1.Objects.ResultPasses;
using CSharpSemester.Lab1.Objects.Routes;
using CSharpSemester.Lab1.Objects.RouteSections.DefaultPathsSections;
using CSharpSemester.Lab1.Objects.RouteSections.ForcePathsSections;
using CSharpSemester.Lab1.Objects.RouteSections.ISections;
using CSharpSemester.Lab1.Objects.RouteSections.StationsSections;
using CSharpSemester.Lab1.Objects.Trains;
using CSharpSemester.Lab1.Objects.ValueObjects.Accuracies;
using CSharpSemester.Lab1.Objects.ValueObjects.Distances;
using CSharpSemester.Lab1.Objects.ValueObjects.SpeedLimits;
using CSharpSemester.Lab1.Objects.ValueObjects.Times;
using CSharpSemester.Lab1.Objects.ValueObjects.Weights;
using Xunit;

namespace CSharpSemester.Lab1.Tests;

public class Test
{
    [Fact]
    public void Simulator_ShouldSucceed_WhenForceRaisesSpeedToTrackLimit()
    {
        // Arrange
        var train = new Train(new Weight(100), new Accuracy(1), 4000);
        var sections = new ISection[]
        {
            new ForcePathSection(new Distance(4), 1000),
            new DefaultPathSection(new Distance(3)),
        };
        var track = new Route(new SpeedLimit(300), sections);

        // Act
        ResultPass result = track.StartRoute(train);

        // Assert
        Assert.IsType<ResultPass.Success>(result);
    }

    [Fact]
    public void Simulator_ShouldFail_WhenForceRaisesSpeedAboveTrackLimit()
    {
        // Arrange
        var train = new Train(new Weight(1000), new Accuracy(1), 4000);
        var sections = new ISection[]
        {
            new ForcePathSection(new Distance(4), 100000),
            new DefaultPathSection(new Distance(3)),
        };
        var track = new Route(new SpeedLimit(1), sections);

        // Act
        ResultPass result = track.StartRoute(train);

        // Assert
        Assert.IsType<ResultPass.Failure>(result);
    }

    [Fact]
    public void Simulator_ShouldSucceed_WhenForceRaisesSpeedToStationLimitAndStationPassed()
    {
        // Arrange
        var train = new Train(new Weight(10), new Accuracy(1), 4000);
        var sections = new ISection[]
        {
            new ForcePathSection(new Distance(4), 100),
            new DefaultPathSection(new Distance(3)),
            new StationSection(new SpeedLimit(20), new Time(1)),
            new DefaultPathSection(new Distance(6)),
        };
        var track = new Route(new SpeedLimit(10), sections);

        // Act
        ResultPass result = track.StartRoute(train);

        // Assert
        Assert.IsType<ResultPass.Success>(result);
    }

    [Fact]
    public void Simulator_ShouldFail_WhenSpeedAboveStationLimitAtStation()
    {
        // Arrange
        var train = new Train(new Weight(100), new Accuracy(1), 4000);
        var sections = new ISection[]
        {
            new ForcePathSection(new Distance(4), 300),
            new StationSection(new SpeedLimit(1), new Time(100)),
            new DefaultPathSection(new Distance(6)),
        };
        var track = new Route(new SpeedLimit(10), sections);

        // Act
        ResultPass result = track.StartRoute(train);

        // Assert
        Assert.IsType<ResultPass.Failure>(result);
    }

    [Fact]
    public void Simulator_ShouldFail_WhenSpeedWithinStationLimitButAboveTrackLimit()
    {
        // Arrange
        var train = new Train(new Weight(10), new Accuracy(1), 4000);
        var sections = new ISection[]
        {
            new ForcePathSection(new Distance(4), 100),
            new DefaultPathSection(new Distance(3)),
            new StationSection(new SpeedLimit(1), new Time(1)),
            new DefaultPathSection(new Distance(6)),
        };
        var track = new Route(new SpeedLimit(9), sections);

        // Act
        ResultPass result = track.StartRoute(train);

        // Assert
        Assert.IsType<ResultPass.Failure>(result);
    }

    [Fact]
    public void Simulator_ShouldFail_WhenTrainCannotMoveOnDefaultPath()
    {
        // Arrange
        var train = new Train(new Weight(10), new Accuracy(1), 4000);
        var sections = new ISection[]
        {
            new DefaultPathSection(new Distance(3)),
        };
        var track = new Route(new SpeedLimit(100), sections);

        // Act
        ResultPass result = track.StartRoute(train);

        // Assert
        Assert.IsType<ResultPass.Failure>(result);
    }

    [Fact]
    public void Simulator_ShouldFail_WhenForceExceedsPermissibleLimit()
    {
        // Arrange
        var train = new Train(new Weight(10), new Accuracy(1), 4000);
        var sections = new ISection[]
        {
            new ForcePathSection(new Distance(4), 100),
            new ForcePathSection(new Distance(4), -200),
        };
        var track = new Route(new SpeedLimit(1000), sections);

        // Act
        ResultPass result = track.StartRoute(train);

        // Assert
        Assert.IsType<ResultPass.Failure>(result);
    }

    [Fact]
    public void Simulator_ShouldSucceed_WhenSpeedCorrectedBeforeStationAndTrackLimit()
    {
        // Arrange
        var train = new Train(new Weight(10), new Accuracy(1), 4000);
        var sections = new ISection[]
        {
            new ForcePathSection(new Distance(4), 100),
            new DefaultPathSection(new Distance(3)),
            new ForcePathSection(new Distance(4), -20),
            new StationSection(new SpeedLimit(9), new Time(1)),
            new DefaultPathSection(new Distance(6)),
            new ForcePathSection(new Distance(4), 110),
            new DefaultPathSection(new Distance(3)),
            new ForcePathSection(new Distance(4), -100),
        };
        var track = new Route(new SpeedLimit(10), sections);

        // Act
        ResultPass result = track.StartRoute(train);

        // Assert
        Assert.IsType<ResultPass.Success>(result);
    }
}