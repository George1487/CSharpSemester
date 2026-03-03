using System;

namespace CSharpSemester.Lab2.NotificationSystems;

public class SoundNotificationSystem : INotificationSystem
{
    public void Notify()
    {
        Console.Beep();
    }
}