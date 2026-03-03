using CSharpSemester.Lab3.Entities;

namespace CSharpSemester.Lab3.Factories;

public class AngryWarriorFactory : IFactoryEntities
{
    public IEntity CreateEntity()
    {
        return new AngryWarrior();
    }
}