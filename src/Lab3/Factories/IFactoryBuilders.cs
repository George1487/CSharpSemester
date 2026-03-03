using CSharpSemester.Lab3.Builders;

namespace CSharpSemester.Lab3.Factories;

public interface IFactoryBuilders
{
    string Name { get; }

    IBuilder CreateEntity();
}