using CSharpSemester.Lab4.Core.Contexts;
using CSharpSemester.Lab4.Core.FileSystems.FileSystemResult;

namespace CSharpSemester.Lab4.Core.Commands;

public class FileMoveCommand : ICommand
{
    private readonly string _fromPath;

    private readonly string _toPath;

    public FileMoveCommand(string fromPath, string toPath)
    {
        _fromPath = fromPath;
        _toPath = toPath;
    }

    public void Execute(IFileSystemContext fileSystemContext)
    {
        if (!fileSystemContext.IsConnected || fileSystemContext.FileSystem == null)
        {
            fileSystemContext.OutPutter.Write("Not connected");
            return;
        }

        ResultMakePath fromPathMade = fileSystemContext.MakePath(_fromPath);
        ResultMakePath toPathMade = fileSystemContext.MakePath(_toPath);
        if (fromPathMade is ResultMakePath.Failure fromPathFailure)
        {
            fileSystemContext.OutPutter.Write(fromPathFailure.Reason);
            return;
        }

        if (toPathMade is ResultMakePath.Failure toPathFailure)
        {
            fileSystemContext.OutPutter.Write(toPathFailure.Reason);
            return;
        }

        var fromPathSuccess = (ResultMakePath.Success)fromPathMade;
        var toPathSuccess = (ResultMakePath.Success)toPathMade;
        ResultFileSystem moveResult = fileSystemContext.FileSystem
            .Move(fromPathSuccess.Path, toPathSuccess.Path);
        if (moveResult is ResultFileSystem.Failure moveFailure)
        {
            fileSystemContext.OutPutter.Write(moveFailure.Reason);
            return;
        }

        var moveSuccess = (ResultFileSystem.Success)moveResult;
        fileSystemContext.OutPutter.Write(moveSuccess.Result);
    }
}