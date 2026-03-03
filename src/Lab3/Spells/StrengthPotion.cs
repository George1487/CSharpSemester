using CSharpSemester.Lab3.Entities;
using CSharpSemester.Lab3.ValueObjects;

namespace CSharpSemester.Lab3.Spells;

public class StrengthPotion : ISpell
{
    public IEntity Apply(IEntity target)
    {
        target.ChangeDamage(new Damage(target.Damage.Value + 5));
        return target;
    }
}