using CSharpSemester.Lab4.Core.Contexts;
using CSharpSemester.Lab4.Core.FileSystems.FileSystemResult;

namespace CSharpSemester.Lab4.Core.Commands;

public class FileCopyCommand : ICommand
{
    private readonly string _fromPath;

    private readonly string _toPath;

    public FileCopyCommand(string fromPath, string toPath)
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

        ResultFileSystem copyResult = fileSystemContext.FileSystem
            .Copy(fromPathSuccess.Path, toPathSuccess.Path);
        if (copyResult is ResultFileSystem.Failure copyFailure)
        {
            fileSystemContext.OutPutter.Write(copyFailure.Reason);
            return;
        }

        var copySuccess = (ResultFileSystem.Success)copyResult;
        fileSystemContext.OutPutter.Write(copySuccess.Result);
    }
}