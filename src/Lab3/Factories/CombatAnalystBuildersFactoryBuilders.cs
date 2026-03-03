using CSharpSemester.Lab3.Builders;

namespace CSharpSemester.Lab3.Factories;

public class CombatAnalystBuildersFactoryBuilders : IFactoryBuilders
{
    public string Name { get; } = "CombatAnalyst";

    public IBuilder CreateEntity()
    {
        return new EntityBuilder()
            .BasedOn(new CombatAnalystFactory())
            .WithStats(2, 4);
    }
}