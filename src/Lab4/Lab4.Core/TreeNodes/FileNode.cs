namespace CSharpSemester.Lab4.Core.TreeNodes;

public class FileNode : INode
{
    public FileNode(string fileName, int level)
    {
        Name = fileName;
        Level = level;
    }

    public string Name { get; }

    public int Level { get; }

    public void Accept(INodeVisitor visitor)
    {
        visitor.Visit(this);
    }
}