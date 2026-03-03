using CSharpSemester.Lab3.Entities;
using CSharpSemester.Lab3.ResultTypes;
using CSharpSemester.Lab3.ValueObjects;

namespace CSharpSemester.Lab3.Modifiers;

public class MagicShield : IEntity
{
    private readonly IEntity _entity;

    private bool _isAvailable = true;

    public MagicShield(IEntity entity)
    {
        _entity = entity;
        _isAvailable = true;
    }

    private MagicShield(IEntity entity, bool isAvailable)
    {
        _entity = entity;
        _isAvailable = isAvailable;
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
    }

    public ResultLifeStatus TakeDamage(int damage)
    {
        if (_isAvailable)
        {
            _isAvailable = false;
            return new ResultLifeStatus.Alive();
        }

        return _entity.TakeDamage(damage);
    }

    public IEntity Clone()
    {
        return new MagicShield(_entity.Clone(), _isAvailable);
    }
}