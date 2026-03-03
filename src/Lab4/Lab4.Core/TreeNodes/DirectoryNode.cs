namespace CSharpSemester.Lab4.Core.TreeNodes;

public class DirectoryNode : INode
{
    public DirectoryNode(string name, int level)
    {
        Name = name;
        Level = level;
    }

    public string Name { get; }

    public int Level { get; }

    public void Accept(INodeVisitor visitor)
    {
        visitor.Visit(this);
    }
}