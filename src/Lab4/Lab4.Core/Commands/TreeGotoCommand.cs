using CSharpSemester.Lab4.Core.Contexts;
using CSharpSemester.Lab4.Core.FileSystems.FileSystemResult;

namespace CSharpSemester.Lab4.Core.Commands;

public class TreeGotoCommand : ICommand
{
    private readonly string _path;

    public TreeGotoCommand(string path)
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
        ResultFileSystem directoryStatus = fileSystemContext.FileSystem
            .DirectoryExists(pathSuccess.Path);
        if (directoryStatus is ResultFileSystem.Failure directoryFailure)
        {
            fileSystemContext.OutPutter.Write(directoryFailure.Reason);
            return;
        }

        var directorySuccess = (ResultFileSystem.Success)directoryStatus;
        fileSystemContext.SetCurrentPath(pathSuccess.Path);
        fileSystemContext.OutPutter.Write(directorySuccess.Result);
    }
}