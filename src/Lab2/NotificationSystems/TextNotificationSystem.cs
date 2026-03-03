using System;

namespace CSharpSemester.Lab2.NotificationSystems;

public class TextNotificationSystem : INotificationSystem
{
    private readonly string _text;

    public TextNotificationSystem(string text)
    {
        _text = text;
    }

    public void Notify()
    {
        Console.WriteLine(_text);
    }
}