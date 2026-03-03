using CSharpSemester.Lab3.Entities;

namespace CSharpSemester.Lab3.Modifiers;

public class AtackSkillFactory : IModifierFactory
{
    public IEntity Apply(IEntity entity)
    {
        return new MagicShield(entity);
    }
}