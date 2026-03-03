using CSharpSemester.Lab3.Entities;

namespace CSharpSemester.Lab3.Spells;

public interface ISpell
{
    IEntity Apply(IEntity target);
}