using CSharpSemester.Lab3.Builders;

namespace CSharpSemester.Lab3.Factories;

public class ImmortalHorrorFactoryBuilders : IFactoryBuilders
{
    public string Name { get; } = "ImmortalHorror";

    public IBuilder CreateEntity()
    {
        return new EntityBuilder()
            .BasedOn(new ImmortalHorrorFactory())
            .WithStats(4, 4);
    }
}