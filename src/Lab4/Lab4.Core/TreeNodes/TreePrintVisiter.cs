using CSharpSemester.Lab4.Core.OutPutters;

namespace CSharpSemester.Lab4.Core.TreeNodes;

public class TreePrintVisiter : INodeVisitor
{
    private readonly IOutPutter _outPutter;

    public TreePrintVisiter(IOutPutter outPutter)
    {
        _outPutter = outPutter;
    }

    public void Visit(FileNode fileNode)
    {
        _outPutter.Write(new string(' ', (fileNode.Level * 4) + 1) + fileNode.Name);
    }

    public void Visit(DirectoryNode directoryNode)
    {
        _outPutter.Write(new string(' ', directoryNode.Level * 4) + directoryNode.Name);
    }
}