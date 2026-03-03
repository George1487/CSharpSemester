using System;
using System.Collections.Generic;
using CSharpSemester.Lab3.Entities;
using CSharpSemester.Lab3.Factories;
using CSharpSemester.Lab3.Modifiers;
using CSharpSemester.Lab3.Spells;
using CSharpSemester.Lab3.ValueObjects;

namespace CSharpSemester.Lab3.Builders;

public class EntityBuilder : IBuilder
{
    private readonly List<IModifierFactory> _modifications;

    private readonly List<ISpell> _spells;

    private int _health;

    private int _damage;

    private IFactoryEntities? _baseEntity;

    public EntityBuilder()
    {
        _modifications = new List<IModifierFactory>();
        _spells = new List<ISpell>();
    }

    public EntityBuilder BasedOn(IFactoryEntities baseEntity)
    {
        _baseEntity = baseEntity;
        return this;
    }

    public EntityBuilder WithStats(int damage, int health)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(health);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage);
        _health = health;
        _damage = damage;
        return this;
    }

    public EntityBuilder WithSpell(ISpell spell)
    {
        _spells.Add(spell);
        return this;
    }

    public EntityBuilder WithModificator(IModifierFactory modificator)
    {
        _modifications.Add(modificator);
        return this;
    }

    public IEntity Build()
    {
        if (_baseEntity is null)
        {
            throw new InvalidOperationException("Base entity not set");
        }

        IEntity entity = _baseEntity.CreateEntity();
        if (_health > 0)
        {
            entity.ChangeHealth(_health);
        }

        if (_damage > 0)
        {
            entity.ChangeDamage(new Damage(_damage));
        }

        foreach (IModifierFactory modification in _modifications)
        {
            entity = modification.Apply(entity);
        }

        foreach (ISpell spell in _spells)
        {
            entity = spell.Apply(entity);
        }

        return entity;
    }
}