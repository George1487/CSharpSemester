using CSharpSemester.Lab3.ResultTypes;
using CSharpSemester.Lab3.ValueObjects;

namespace CSharpSemester.Lab3.Entities;

public class AngryWarrior : IEntity
{
    public Damage Damage { get; private set; } = new Damage(0);

    public int Health { get; private set; }

    public void Attack(IEntity target)
    {
        target.TakeDamage(Damage.Value);
    }

    public void ChangeDamage(Damage damage)
    {
        Damage = damage;
    }

    public void ChangeHealth(int health)
    {
        Health = health;
    }

    public ResultLifeStatus TakeDamage(int damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            return new ResultLifeStatus.Dead();
        }

        Damage = new Damage(Damage.Value * 2);
        return new ResultLifeStatus.Alive();
    }

    public IEntity Clone()
    {
        return new AngryWarrior { Damage = Damage, Health = Health };
    }
}