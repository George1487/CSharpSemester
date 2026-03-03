using CSharpSemester.Lab3.Builders;

namespace CSharpSemester.Lab3.Factories;

public class MimicChestFactoryBuilders : IFactoryBuilders
{
    public string Name { get; } = "MimicChest";

    public IBuilder CreateEntity()
    {
        return new EntityBuilder()
            .BasedOn(new MimicChestFactory())
            .WithStats(1, 1);
    }
}