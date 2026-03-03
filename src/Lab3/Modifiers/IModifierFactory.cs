using CSharpSemester.Lab3.Entities;

namespace CSharpSemester.Lab3.Modifiers;

public interface IModifierFactory
{
    IEntity Apply(IEntity entity);
}