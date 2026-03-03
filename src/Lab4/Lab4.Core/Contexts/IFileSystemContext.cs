using CSharpSemester.Lab4.Core.FileSystems;
using CSharpSemester.Lab4.Core.OutPutters;

namespace CSharpSemester.Lab4.Core.Contexts;

public interface IFileSystemContext
{
    IFileSystem? FileSystem { get; }

    IOutPutter OutPutter { get; }

    IPathManager PathManager { get; }

    bool IsConnected { get; }

    void SetCurrentPath(string path);

    string RootPath { get; }

    string CurrentPath { get; }

    ResultMakePath MakePath(string path);

    void Connect(IFileSystem fileSystem, string path);

    void Disconnect();
}