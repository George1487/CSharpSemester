using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpSemester.Lab4.Core.Contexts;

public class PathManager : IPathManager
{
    public ResultMakePath MakePath(string path, string rootPath, string currentPath)
    {
        string result;

        if (string.IsNullOrWhiteSpace(path))
        {
            return new ResultMakePath.Failure("No path specified");
        }

        if (path == ".")
        {
            result = currentPath;
        }
        else if (path.StartsWith('/'))
        {
            result = rootPath + path;
        }
        else
        {
            result = currentPath + '/' + path;
        }

        string[] parts = result.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var pathWithOutDots = new Stack<string>();

        foreach (string part in parts)
        {
            if (part == ".")
            {
                continue;
            }

            if (part == "..")
            {
                if (pathWithOutDots.Count > 0)
                {
                    pathWithOutDots.Pop();
                }

                continue;
            }

            pathWithOutDots.Push(part);
        }

        result = '/' + string.Join("/", pathWithOutDots.Reverse());

        bool insideRoot = rootPath == "/" || result == rootPath ||
                          result.StartsWith(rootPath + '/', StringComparison.Ordinal);

        if (!insideRoot)
        {
            return new ResultMakePath.Failure("Out of root");
        }

        return new ResultMakePath.Success(result);
    }
}