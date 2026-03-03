namespace CSharpSemester.Lab4.Core.TreeNodes;

public interface INode
{
    void Accept(INodeVisitor visitor);
}