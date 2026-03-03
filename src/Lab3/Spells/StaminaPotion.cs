using CSharpSemester.Lab3.Entities;

namespace CSharpSemester.Lab3.Spells;

public class StaminaPotion : ISpell
{
    public IEntity Apply(IEntity target)
    {
        target.ChangeHealth(target.Health + 5);
        return target;
    }
}