using CSharpSemester.Lab4.Core.Contexts;
using CSharpSemester.Lab4.Core.FileSystems.FileSystemResult;
using CSharpSemester.Lab4.Core.TreeNodes;

namespace CSharpSemester.Lab4.Core.Commands;

public class TreeListCommand : ICommand
{
    private readonly int _depth;

    public TreeListCommand(int depth)
    {
        _depth = depth;
    }

    public void Execute(IFileSystemContext fileSystemContext)
    {
        var visitor = new TreePrintVisiter(fileSystemContext.OutPutter);
        if (!fileSystemContext.IsConnected || fileSystemContext.FileSystem == null)
        {
            fileSystemContext.OutPutter.Write("Not connected");
            return;
        }

        if (_depth < 0)
        {
            fileSystemContext.OutPutter.Write("Depth is negative");
            return;
        }

        ResultFileSystem result = fileSystemContext.FileSystem.ListTree(
            _depth,
            fileSystemContext.CurrentPath,
            visitor,
            0);

        if (result is ResultFileSystem.Failure failure)
        {
            fileSystemContext.OutPutter.Write(failure.Reason);
        }
    }
}