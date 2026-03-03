using CSharpSemester.Lab3.Entities;
using CSharpSemester.Lab3.ValueObjects;

namespace CSharpSemester.Lab3.Spells;

public class MagicMirror : ISpell
{
    public IEntity Apply(IEntity target)
    {
        Damage oldDamage = target.Damage;
        int oldHealth = target.Health;

        target.ChangeDamage(new Damage(oldHealth));
        target.ChangeHealth(oldDamage.Value);

        return target;
    }
}