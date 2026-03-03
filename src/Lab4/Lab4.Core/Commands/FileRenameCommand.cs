using CSharpSemester.Lab4.Core.Contexts;
using CSharpSemester.Lab4.Core.FileSystems.FileSystemResult;

namespace CSharpSemester.Lab4.Core.Commands;

public class FileRenameCommand : ICommand
{
    private readonly string _path;

    private readonly string _name;

    public FileRenameCommand(string path, string name)
    {
        _path = path;
        _name = name;
    }

    public void Execute(IFileSystemContext fileSystemContext)
    {
        if (!fileSystemContext.IsConnected || fileSystemContext.FileSystem == null)
        {
            fileSystemContext.OutPutter.Write("Not connected");
            return;
        }

        ResultMakePath pathMade = fileSystemContext.MakePath(_path);
        if (pathMade is ResultMakePath.Failure fail)
        {
            fileSystemContext.OutPutter.Write(fail.Reason);
            return;
        }

        var pathSuccess = (ResultMakePath.Success)pathMade;
        ResultFileSystem renameResult = fileSystemContext.FileSystem.Rename(pathSuccess.Path, _name);
        if (renameResult is ResultFileSystem.Failure renameFailure)
        {
            fileSystemContext.OutPutter.Write(renameFailure.Reason);
            return;
        }

        var renameSuccess = (ResultFileSystem.Success)renameResult;
        fileSystemContext.OutPutter.Write(renameSuccess.Result);
    }
}