using CSharpSemester.Lab4.Core.FileSystems.FileSystemResult;
using CSharpSemester.Lab4.Core.TreeNodes;

namespace CSharpSemester.Lab4.Core.FileSystems;

public interface IFileSystem
{
    ResultFileSystem DirectoryExists(string path);

    ResultFileSystem Read(string path);

    ResultFileSystem Copy(string fromPath, string toPath);

    ResultFileSystem Delete(string path);

    ResultFileSystem Move(string fromPath, string toPath);

    ResultFileSystem Rename(string path, string newName);

    ResultFileSystem ListTree(int depth, string currentDirectory, INodeVisitor visitor, int level);
}