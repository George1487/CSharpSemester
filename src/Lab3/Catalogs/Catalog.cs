using System.Collections.Generic;
using CSharpSemester.Lab3.Entities;
using CSharpSemester.Lab3.Factories;

namespace CSharpSemester.Lab3.Catalogs;

public class Catalog : ICatalog
{
    private readonly Dictionary<string, IFactoryBuilders> _factories = new();

    public void AddFactory(IFactoryBuilders factoryBuilders)
    {
        _factories[factoryBuilders.Name] = factoryBuilders;
    }

    public IEntity CreateEntity(string name)
    {
        return _factories[name].CreateEntity().Build();
    }
}
