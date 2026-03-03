using System;
using System.IO;
using CSharpSemester.Lab4.Core.FileSystems.FileSystemResult;
using CSharpSemester.Lab4.Core.TreeNodes;

namespace CSharpSemester.Lab4.Core.FileSystems;

public class LocalFileSystem : IFileSystem
{
    public ResultFileSystem DirectoryExists(string path)
    {
        if (Directory.Exists(path))
        {
            return new ResultFileSystem.Success("Done");
        }

        return new ResultFileSystem.Failure("Directory not found");
    }

    public ResultFileSystem Read(string path)
    {
        if (File.Exists(path))
        {
            string result = File.ReadAllText(path);
            return new ResultFileSystem.Success(result);
        }

        return new ResultFileSystem.Failure("File not found");
    }

    public ResultFileSystem Copy(string fromPath, string toPath)
    {
        if (!File.Exists(fromPath))
            return new ResultFileSystem.Failure("File not found");

        if (!Directory.Exists(toPath))
            return new ResultFileSystem.Failure("Directory not found");

        string target = Path.Combine(toPath, Path.GetFileName(fromPath));

        if (File.Exists(target))
            return new ResultFileSystem.Failure("File already exists");

        File.Copy(fromPath, target);

        return new ResultFileSystem.Success("Done");
    }

    public ResultFileSystem Delete(string path)
    {
        if (!File.Exists(path))
        {
            return new ResultFileSystem.Failure("File not found");
        }

        File.Delete(path);
        return new ResultFileSystem.Success("File deleted");
    }

    public ResultFileSystem Move(string fromPath, string toPath)
    {
        if (!File.Exists(fromPath))
            return new ResultFileSystem.Failure("File not found");

        if (!Directory.Exists(toPath))
            return new ResultFileSystem.Failure("Directory not found");

        string target = Path.Combine(toPath, Path.GetFileName(fromPath));

        if (File.Exists(target))
            return new ResultFileSystem.Failure("File already exists");

        File.Move(fromPath, target);
        return new ResultFileSystem.Success("Done");
    }

    public ResultFileSystem Rename(string path, string newName)
    {
        if (!File.Exists(path))
        {
            return new ResultFileSystem.Failure("File not found");
        }

        if (newName.Contains('/', StringComparison.Ordinal) ||
            newName.Contains('\\', StringComparison.Ordinal))
        {
            return new ResultFileSystem.Failure("Invalid name");
        }

        string? directory = Path.GetDirectoryName(path);
        if (string.IsNullOrEmpty(directory))
        {
            return new ResultFileSystem.Failure("Incorrect path");
        }

        string newFullPath = Path.Combine(directory, newName);

        if (File.Exists(newFullPath))
        {
            return new ResultFileSystem.Failure("File already exists");
        }

        File.Move(path, newFullPath);
        return new ResultFileSystem.Success("Done");
    }

    public ResultFileSystem ListTree(
        int depth,
        string currentDirectory,
        INodeVisitor visitor,
        int level)
    {
        try
        {
            string directoryName = Path.GetFileName(currentDirectory);
            var directoryNode = new DirectoryNode(directoryName, level);
            visitor.Visit(directoryNode);

            if (depth == 0)
            {
                return new ResultFileSystem.Success("Done");
            }

            foreach (string directory in Directory.EnumerateDirectories(currentDirectory))
            {
                ListTree(depth - 1, directory, visitor, level + 1);
            }

            foreach (string file in Directory.EnumerateFiles(currentDirectory))
            {
                var fileNode = new FileNode(Path.GetFileName(file), level);
                visitor.Visit(fileNode);
            }

            return new ResultFileSystem.Success("Done");
        }
        catch (UnauthorizedAccessException)
        {
            return new ResultFileSystem.Failure("Access denied");
        }
        catch (DirectoryNotFoundException)
        {
            return new ResultFileSystem.Failure("Directory not found");
        }
    }
}