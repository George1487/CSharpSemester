using CSharpSemester.Lab4.Core.Contexts;
using CSharpSemester.Lab4.Core.FileSystems;
using CSharpSemester.Lab4.Core.FileSystems.FileSystemResult;

namespace CSharpSemester.Lab4.Core.Commands;

public class LocalConnectCommand : ICommand
{
    private readonly string _path;

    public LocalConnectCommand(string path)
    {
        _path = path;
    }

    public void Execute(IFileSystemContext fileSystemContext)
    {
        if (!_path.StartsWith('/'))
        {
            fileSystemContext.OutPutter.Write("Address must be an absolute path");
            return;
        }

        var localSystem = new LocalFileSystem();
        ResultFileSystem existenceStatus = localSystem.DirectoryExists(_path);
        if (existenceStatus is ResultFileSystem.Failure existenceFailure)
        {
            fileSystemContext.OutPutter.Write(existenceFailure.Reason);
            return;
        }

        var existenceSuccess = (ResultFileSystem.Success)existenceStatus;
        fileSystemContext.Connect(localSystem, _path);
        fileSystemContext.OutPutter.Write(existenceSuccess.Result);
    }
}