using CSharpSemester.Lab3.Entities;

namespace CSharpSemester.Lab3.Factories;

public class ImmortalHorrorFactory : IFactoryEntities
{
    public IEntity CreateEntity()
    {
        return new ImmortalHorror();
    }
}