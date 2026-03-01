using CSharpSemester.Lab1.Objects.RouteSections.ISections;
using CSharpSemester.Lab1.Objects.Trains;
using CSharpSemester.Lab1.Objects.ResultChecks;
using CSharpSemester.Lab1.Objects.ResultPasses;
using CSharpSemester.Lab1.Objects.ValueObjects.Distances;

namespace CSharpSemester.Lab1.Objects.RouteSections.ForcePathsSections;

public class ForcePathSection : ISection
{
    private readonly Distance _distance;
    private readonly double _force;

    public ForcePathSection(Distance distance, double force)
    {
        _distance = distance;
        _force = force;
    }

    public ResultPass Pass(Train train)
    {
        if (train.TryToApplyForce(_force) is ResultTryToApplyForce.Failure)
        {
            return new ResultPass.Failure(0);
        }

        train.ApplyImpulse(_force);
        return train.Move(_distance.Value);
    }
}