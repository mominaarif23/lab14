using FactoryDP.Interfaces;

namespace FactoryDP.Notifications;

/// <summary>
/// Concrete product for sending notifications via SMS.
/// </summary>
public class SmsNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"SMS sent: {message}");
    }
}
