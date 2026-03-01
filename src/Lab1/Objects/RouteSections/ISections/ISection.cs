using CSharpSemester.Lab1.Objects.Trains;
using CSharpSemester.Lab1.Objects.ResultPasses;

namespace CSharpSemester.Lab1.Objects.RouteSections.ISections;

public interface ISection
{
    ResultPass Pass(Train train);
}