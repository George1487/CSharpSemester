using CSharpSemester.Lab3.Entities;
using CSharpSemester.Lab3.Factories;

namespace CSharpSemester.Lab3.Catalogs;

public interface ICatalog
{
    void AddFactory(IFactoryBuilders factoryBuilders);

    IEntity CreateEntity(string name);
}