using CSharpSemester.Lab3.Entities;
using CSharpSemester.Lab3.ResultTypes;
using CSharpSemester.Lab3.ValueObjects;

namespace CSharpSemester.Lab3.Modifiers;

public class AttackSkill : IEntity
{
    private readonly IEntity _entity;

    public AttackSkill(IEntity entity)
    {
        _entity = entity;
    }

    public Damage Damage => _entity.Damage;

    public int Health => _entity.Health;

    public void ChangeDamage(Damage damage)
    {
        _entity.ChangeDamage(damage);
    }

    public void ChangeHealth(int health)
    {
        _entity.ChangeHealth(health);
    }

    public void Attack(IEntity target)
    {
        _entity.Attack(target);
        if (_entity.Health > 0)
        {
            _entity.Attack(target);
        }
    }

    public ResultLifeStatus TakeDamage(int damage)
    {
        return _entity.TakeDamage(damage);
    }

    public IEntity Clone()
    {
        return new AttackSkill(_entity.Clone());
    }
}