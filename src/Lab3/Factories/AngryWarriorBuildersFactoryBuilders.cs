using CSharpSemester.Lab3.Builders;

namespace CSharpSemester.Lab3.Factories;

public class AngryWarriorBuildersFactoryBuilders : IFactoryBuilders
{
    public string Name { get; } = "AngryWarrior";

    public IBuilder CreateEntity()
    {
        return new EntityBuilder()
            .BasedOn(new AngryWarriorFactory())
            .WithStats(1, 6);
    }
}