using CSharpSemester.Lab4.Core.Contexts;
using CSharpSemester.Lab4.Core.FileSystems.FileSystemResult;

namespace CSharpSemester.Lab4.Core.Commands;

public class FileDeleteCommand : ICommand
{
    private readonly string _path;

    public FileDeleteCommand(string path)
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
        ResultFileSystem deleteStatus = fileSystemContext.FileSystem.Delete(pathSuccess.Path);

        if (deleteStatus is ResultFileSystem.Failure deleteFailure)
        {
            fileSystemContext.OutPutter.Write(deleteFailure.Reason);
            return;
        }

        var deleteSuccess = (ResultFileSystem.Success)deleteStatus;
        fileSystemContext.OutPutter.Write(deleteSuccess.Result);
    }
}