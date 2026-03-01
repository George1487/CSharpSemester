using System.Collections.Generic;
using CSharpSemester.Lab1.Objects.RouteSections.ISections;
using CSharpSemester.Lab1.Objects.Trains;
using CSharpSemester.Lab1.Objects.ValueObjects.SpeedLimits;
using CSharpSemester.Lab1.Objects.ResultChecks;
using CSharpSemester.Lab1.Objects.ResultPasses;

namespace CSharpSemester.Lab1.Objects.Routes;

public class Route
{
    private readonly SpeedLimit _speedLimit;

    private readonly IReadOnlyCollection<ISection> _sections;

    public Route(SpeedLimit speedLimit, IReadOnlyCollection<ISection> sections)
    {
        _speedLimit = speedLimit;
        _sections = sections;
    }

    public ResultPass StartRoute(Train train)
    {
        double time = 0;
        foreach (ISection section in _sections)
        {
            ResultPass resultPass = section.Pass(train);
            if (resultPass is ResultPass.Failure)
            {
                return resultPass;
            }

            if (resultPass is ResultPass.Success success)
            {
                time += success.Time;
            }
        }

        if (train.CheckSpeedLimit(_speedLimit) is ResultCheckSpeedLimit.Failure)
        {
            return new ResultPass.Failure(0);
        }

        return new ResultPass.Success(time);
    }
}