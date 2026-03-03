using CSharpSemester.Lab3.Entities;
using CSharpSemester.Lab3.Modifiers;

namespace CSharpSemester.Lab3.Spells;

public class DefendAmulet : ISpell
{
    public IEntity Apply(IEntity target)
    {
        return new MagicShield(target);
    }
}