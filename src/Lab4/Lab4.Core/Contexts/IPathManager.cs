namespace CSharpSemester.Lab4.Core.Contexts;

public interface IPathManager
{
    ResultMakePath MakePath(string path, string rootPath, string currentPath);
}