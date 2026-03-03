using CSharpSemester.Lab3.Builders;
using CSharpSemester.Lab3.Modifiers;

namespace CSharpSemester.Lab3.Factories;

public class AmuletsMasterBuildersFactoryBuilders : IFactoryBuilders
{
    public string Name { get; } = "AmuletsMaster";

    public IBuilder CreateEntity()
    {
        return new EntityBuilder()
            .BasedOn(new AmuletsMasterFactory())
            .WithStats(5, 2)
            .WithModificator(new ShieldFactory())
            .WithModificator(new AtackSkillFactory());
    }
}