using CSharpSemester.Lab4.Core.Contexts;
using CSharpSemester.Lab4.Core.FileSystems.FileSystemResult;

namespace CSharpSemester.Lab4.Core.Commands;

public class ConsoleFileShowCommand : ICommand
{
    private readonly string _path;

    public ConsoleFileShowCommand(string path)
    {
        _path = path;
    }

    public void Execute(IFileSystemContext fileSystemContext)
    {
        if (!fileSystemContext.IsConnected || fileSystemContext.FileSystem == null)
        {
            fileSystemContext.OutPutter.Write("Not connected");
            return;
        }

        ResultMakePath pathMade = fileSystemContext.MakePath(_path);
        if (pathMade is ResultMakePath.Failure pathFailure)
        {
            fileSystemContext.OutPutter.Write(pathFailure.Reason);
            return;
        }

        var pathSuccess = (ResultMakePath.Success)pathMade;
        ResultFileSystem fileRead = fileSystemContext.FileSystem.Read(pathSuccess.Path);
        if (fileRead is ResultFileSystem.Failure fileFailure)
        {
            fileSystemContext.OutPutter.Write(fileFailure.Reason);
            return;
        }

        var fileSuccess = (ResultFileSystem.Success)fileRead;
        fileSystemContext.OutPutter.Write(fileSuccess.Result);
    }
}