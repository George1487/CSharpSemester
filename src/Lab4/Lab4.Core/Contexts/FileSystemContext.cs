using CSharpSemester.Lab4.Core.FileSystems;
using CSharpSemester.Lab4.Core.OutPutters;

namespace CSharpSemester.Lab4.Core.Contexts;

public class FileSystemContext : IFileSystemContext
{
    public FileSystemContext(IOutPutter outPutter, IPathManager pathManager)
    {
        OutPutter = outPutter;
        PathManager = pathManager;
    }

    public IFileSystem? FileSystem { get; private set; }

    public IOutPutter OutPutter { get; }

    public IPathManager PathManager { get; }

    public bool IsConnected { get; private set; }

    public string RootPath { get; private set; } = string.Empty;

    public string CurrentPath { get; private set; } = string.Empty;

    public void SetCurrentPath(string path)
    {
        CurrentPath = path;
    }

    public ResultMakePath MakePath(string path)
    {
        return PathManager.MakePath(path, RootPath, CurrentPath);
    }

    public void Connect(IFileSystem fileSystem, string path)
    {
        FileSystem = fileSystem;
        IsConnected = true;
        RootPath = path;
        CurrentPath = path;
    }

    public void Disconnect()
    {
        if (IsConnected)
        {
            FileSystem = null;
            IsConnected = false;
            RootPath = string.Empty;
            CurrentPath = string.Empty;
        }
    }
}