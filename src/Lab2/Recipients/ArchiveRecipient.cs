using CSharpSemester.Lab2.Archivers;
using CSharpSemester.Lab2.Messages;

namespace CSharpSemester.Lab2.Recipients;

public class ArchiveRecipient : IRecipient
{
    private readonly IArchiver _archiver;

    public ArchiveRecipient(IArchiver archiver)
    {
        _archiver = archiver;
    }

    public void GetMessage(Message message)
    {
        _archiver.Archive(message);
    }
}