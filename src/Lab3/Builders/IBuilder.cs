using CSharpSemester.Lab3.Entities;
using CSharpSemester.Lab3.Factories;
using CSharpSemester.Lab3.Modifiers;
using CSharpSemester.Lab3.Spells;

namespace CSharpSemester.Lab3.Builders;

public interface IBuilder
{
    EntityBuilder BasedOn(IFactoryEntities baseEntity);

    EntityBuilder WithStats(int damage, int health);

    EntityBuilder WithSpell(ISpell spell);

    EntityBuilder WithModificator(IModifierFactory modificator);

    IEntity Build();
}