using CSharpSemester.Lab4.Core.Contexts;

namespace CSharpSemester.Lab4.Core.Commands;

public interface ICommand
{
    void Execute(IFileSystemContext fileSystemContext);
}