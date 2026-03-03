using CSharpSemester.Lab2.Archivers;
using CSharpSemester.Lab2.MessageFormatters;
using CSharpSemester.Lab2.Messages;
using CSharpSemester.Lab2.Recipients;
using CSharpSemester.Lab2.ResultTypes;
using CSharpSemester.Lab2.Sinks;
using CSharpSemester.Lab2.Topics;
using CSharpSemester.Lab2.Users;
using CSharpSemester.Lab2.ValueObjects;
using NSubstitute;
using Xunit;

namespace CSharpSemester.Lab2.Tests;

public class Test
{
    [Fact]
    public void User_ShouldHaveUnreadStatus_WhenMessageIsReceived()
    {
        // arrange
        var message = new Message("t", "b", new PriorityLevel(2));
        var user = new User();

        // action
        user.GetMessage(message);

        // assert
        ResultGetMessageStatus status = user.UserMessages[message];
        Assert.IsType<ResultGetMessageStatus.Unread>(status);
    }

    [Fact]
    public void UserMessage_ShouldBecomeRead_WhenMarkedAsRead()
    {
        // arrange
        var message = new Message("t", "b", new PriorityLevel(2));
        var user = new User();

        // action
        user.GetMessage(message);
        user.MarkMessageAsRead(message);

        // assert
        ResultGetMessageStatus status = user.UserMessages[message];
        Assert.IsType<ResultGetMessageStatus.Read>(status);
    }

    [Fact]
    public void UserMessage_ShouldFail_WhenMarkedAsReadTwice()
    {
        // arrange
        var message = new Message("title", "body", new PriorityLevel(2));
        var user = new User();

        // action
        user.GetMessage(message);
        user.MarkMessageAsRead(message);
        ResultMark result = user.MarkMessageAsRead(message);

        // assert
        Assert.IsType<ResultMark.Failure>(result);
    }

    [Fact]
    public void ImportanceFilterRecipient_ShouldBlockMessage_WhenPriorityIsBelowThreshold()
    {
        // arrange
        IRecipient inner = Substitute.For<IRecipient>();
        var filter = new ImportanceFilterRecipient(new PriorityLevel(5), inner);
        var message = new Message("title", "body", new PriorityLevel(3));

        // action
        filter.GetMessage(message);

        // assert
        inner.DidNotReceive().GetMessage(Arg.Any<Message>());
    }

    [Fact]
    public void LoggingRecipient_ShouldLogMessage_WhenMessageIsSent()
    {
        // arrange
        IRecipient inner = Substitute.For<IRecipient>();
        ISink sink = Substitute.For<ISink>();
        var loggingRecipient = new LoggingRecipient(inner, sink);
        var message = new Message("title", "body", new PriorityLevel(3));

        // action
        loggingRecipient.GetMessage(message);

        // assert
        sink.Received(1).Send(Arg.Any<string>());
        inner.Received(1).GetMessage(message);
    }

    [Fact]
    public void FormatterArchiver_ShouldFormatAndSendMessage_WhenArchivingMessage()
    {
        // arrange
        IMessageFormatter formatter = Substitute.For<IMessageFormatter>();
        var archived = new FormatterArchiver(formatter);
        var message = new Message("title", "body", new PriorityLevel(3));

        // action
        archived.Archive(message);

        // assert
        formatter.Received(1).WriteBody(message.MessageBody);
    }

    [Fact]
    public void GroupRecipient_ShouldDeliverMessageOnce_WhenUserHasMultipleRecipientsWithFilter()
    {
        // arrange
        var message = new Message("title", "body", new PriorityLevel(3));
        var user = new User();
        var recipients = new IRecipient[]
        {
            new ImportanceFilterRecipient(new PriorityLevel(2), new UserRecipient(user)),
            new ImportanceFilterRecipient(new PriorityLevel(4), new UserRecipient(user)),
        };
        var topic = new Topic("name", recipients);

        // action
        topic.GetMessage(message);

        // assert
        Assert.Equivalent(user.UserMessages.Count, 1);
    }
}