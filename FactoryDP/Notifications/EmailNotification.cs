using FactoryDP.Interfaces;

namespace FactoryDP.Notifications;

/// <summary>
/// Concrete product for sending notifications via Email.
/// </summary>
public class EmailNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"Email sent: {message}");
    }
}
