using CSharpSemester.Lab1.Objects.RouteSections.ISections;
using CSharpSemester.Lab1.Objects.Trains;
using CSharpSemester.Lab1.Objects.ValueObjects.SpeedLimits;
using CSharpSemester.Lab1.Objects.ResultChecks;
using CSharpSemester.Lab1.Objects.ResultPasses;
using CSharpSemester.Lab1.Objects.ValueObjects.Times;

namespace CSharpSemester.Lab1.Objects.RouteSections.StationsSections;

public class StationSection : ISection
{
    private readonly Time _timeSpent;

    private readonly SpeedLimit _speedLimit;

    public StationSection(SpeedLimit speedLimit, Time timeSpent)
    {
        _speedLimit = speedLimit;
        _timeSpent = timeSpent;
    }

    public ResultPass Pass(Train train)
    {
        if (train.CheckSpeedLimit(_speedLimit) is ResultCheckSpeedLimit.Failure)
        {
            return new ResultPass.Failure(0);
        }

        return new ResultPass.Success(_timeSpent.Value);
    }
}