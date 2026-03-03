using CSharpSemester.Lab2.Messages;

namespace CSharpSemester.Lab2.Archivers;

public interface IArchiver
{
    void Archive(Message message);
}