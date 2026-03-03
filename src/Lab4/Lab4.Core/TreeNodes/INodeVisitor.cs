namespace CSharpSemester.Lab4.Core.TreeNodes;

public interface INodeVisitor
{
    void Visit(FileNode fileNode);

    void Visit(DirectoryNode directoryNode);
}