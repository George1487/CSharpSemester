using CSharpSemester.Lab3.ResultTypes;
using CSharpSemester.Lab3.ValueObjects;

namespace CSharpSemester.Lab3.Entities;

public interface IEntity
{
    Damage Damage { get; }

    int Health { get; }

    void ChangeDamage(Damage damage);

    void ChangeHealth(int health);

    void Attack(IEntity target);

    ResultLifeStatus TakeDamage(int damage);

    IEntity Clone();
}