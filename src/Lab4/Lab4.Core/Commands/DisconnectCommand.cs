using CSharpSemester.Lab4.Core.Contexts;

namespace CSharpSemester.Lab4.Core.Commands;

public class DisconnectCommand : ICommand
{
    public void Execute(IFileSystemContext fileSystemContext)
    {
        if (fileSystemContext.IsConnected == false)
        {
            fileSystemContext.OutPutter.Write("Already disconnected");
            return;
        }

        fileSystemContext.Disconnect();
        fileSystemContext.OutPutter.Write("Done");
    }
}