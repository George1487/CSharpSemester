using CSharpSemester.Lab3.Entities;

namespace CSharpSemester.Lab3.Factories;

public class AmuletsMasterFactory : IFactoryEntities
{
    public IEntity CreateEntity()
    {
        return new AmuletsMaster();
    }
}