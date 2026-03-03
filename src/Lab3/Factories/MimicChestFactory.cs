using CSharpSemester.Lab3.Entities;

namespace CSharpSemester.Lab3.Factories;

public class MimicChestFactory : IFactoryEntities
{
    public IEntity CreateEntity()
    {
        return new MimicChest();
    }
}