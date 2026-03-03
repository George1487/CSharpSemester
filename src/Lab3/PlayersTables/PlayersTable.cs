using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using CSharpSemester.Lab3.Catalogs;
using CSharpSemester.Lab3.Entities;
using CSharpSemester.Lab3.Modifiers;
using CSharpSemester.Lab3.Spells;

namespace CSharpSemester.Lab3.PlayersTables;

public class PlayersTable
{
    private const int EntitiesLimit = 7;

    private readonly List<IEntity?> _entities = new List<IEntity?>(EntitiesLimit);

    public bool AddFromCatalog(string name, ICatalog catalog)
    {
        if (_entities.Count < 7)
        {
            _entities.Add(catalog.CreateEntity(name));
            return true;
        }

        return false;
    }

    public bool AddSpell(ISpell spell, int entityId)
    {
        IEntity? entity = _entities[entityId];
        if (entity != null)
        {
            _entities[entityId] = spell.Apply(entity);
            return true;
        }

        return false;
    }

    public bool AddModification(IModifierFactory modificate, int entityId)
    {
        IEntity? entity = _entities[entityId];
        if (entity != null)
        {
            _entities[entityId] = modificate.Apply(entity);
            return true;
        }

        return false;
    }

    public IEntity? FindAttacker()
    {
        var alive = _entities
            .Where(entity => entity is { Health: > 0, Damage.Value: > 0 })
            .ToList();
        if (alive.Count == 0)
        {
            return null;
        }

        return alive[RandomNumberGenerator.GetInt32(0, alive.Count)];
    }

    public IEntity? FindAttacked()
    {
        var alive = _entities
            .Where(entity => entity != null && entity.Health > 0)
            .ToList();
        if (alive.Count == 0)
        {
            return null;
        }

        return alive[RandomNumberGenerator.GetInt32(0, alive.Count)];
    }

    public PlayersTable CloneTable()
    {
        var clonedTable = new PlayersTable();

        for (int i = 0; i < _entities.Count; i++)
        {
            IEntity? entity = _entities[i];

            if (entity is null)
                clonedTable._entities.Add(null);
            else
                clonedTable._entities.Add(entity.Clone());
        }

        return clonedTable;
    }
}