using CSharpSemester.Lab1.Objects.RouteSections.ISections;
using CSharpSemester.Lab1.Objects.Trains;
using CSharpSemester.Lab1.Objects.ResultPasses;
using CSharpSemester.Lab1.Objects.ValueObjects.Distances;

namespace CSharpSemester.Lab1.Objects.RouteSections.DefaultPathsSections;

public class DefaultPathSection : ISection
{
    private readonly Distance _distance;

    public DefaultPathSection(Distance distance)
    {
        _distance = distance;
    }

    public ResultPass Pass(Train train)
    {
        return train.Move(_distance.Value);
    }
}